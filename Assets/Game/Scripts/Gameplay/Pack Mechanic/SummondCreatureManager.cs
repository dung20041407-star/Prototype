using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SummonedCreatureManager : MonoBehaviour
{
    private const int MaxSummonedSlots = 5;

    [Header("References")]
    [SerializeField] private BackpackInventory backpackInventory;
    [SerializeField] private Transform playerPack;
    [SerializeField] private PackAnchor playerFactionAnchor;

    [Header("Spawn")]
    [SerializeField] private Transform summonPoint;

    [Header("Test")]
    [SerializeField] private int testBackpackSlotIndex;

    private CreatureItem[] summonedItems =
        new CreatureItem[MaxSummonedSlots];

    private GameObject[] summonedObjects =
        new GameObject[MaxSummonedSlots];

    public event Action OnSummonedCreaturesChanged;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            Summon(testBackpackSlotIndex);
        }

        if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            DebugSummonedCreatures();
        }
    }

    // =========================================================
    // SUMMON
    // =========================================================

    public bool Summon(int backpackSlotIndex)
    {
        if (backpackInventory == null ||
            playerPack == null ||
            playerFactionAnchor == null)
        {
            Debug.LogError(
                "[Summon] Missing Backpack, Player Pack or Player Faction Anchor."
            );

            return false;
        }

        InventoryItem item =
            backpackInventory.GetItem(backpackSlotIndex);

        if (item is not CreatureItem creature)
        {
            Debug.LogWarning(
                $"[Summon] Backpack slot {backpackSlotIndex} is not a Creature."
            );

            return false;
        }

        if (creature.data == null)
        {
            Debug.LogError("[Summon] CreatureSO is missing.");
            return false;
        }

        if (creature.isSummoned)
        {
            Debug.LogWarning(
                $"[Summon] {creature.data.name} is already summoned."
            );

            return false;
        }

        if (creature.data.playerPrefab == null)
        {
            Debug.LogError(
                $"[Summon] Player Prefab is missing in {creature.data.name}."
            );

            return false;
        }

        CreatureIdentity prefabIdentity =
            creature.data.playerPrefab.GetComponent<CreatureIdentity>();

        if (prefabIdentity == null)
        {
            Debug.LogError(
                $"[Summon] CreatureIdentity is missing in {creature.data.name} prefab."
            );

            return false;
        }

        if (prefabIdentity.Species == CreatureSpecies.None)
        {
            Debug.LogError(
                $"[Summon] Species is not configured in {creature.data.name} prefab."
            );

            return false;
        }

        int summonedSlotIndex = FindEmptySlot();

        if (summonedSlotIndex < 0)
        {
            Debug.LogWarning(
                "[Summon] All 5 summoned slots are occupied."
            );

            return false;
        }

        Vector3 spawnPosition = summonPoint != null
            ? summonPoint.position
            : transform.position;

        GameObject summonedObject = Instantiate(
            creature.data.playerPrefab,
            spawnPosition,
            Quaternion.identity,
            playerPack
        );

        CreatureIdentity identity =
            summonedObject.GetComponent<CreatureIdentity>();

        EnemyHealthAndStability health =
            summonedObject.GetComponent<EnemyHealthAndStability>();

        PackMember packMember =
            summonedObject.GetComponent<PackMember>();

        if (identity == null || health == null || packMember == null)
        {
            Debug.LogError(
                $"[Summon] {summonedObject.name} is missing " +
                "CreatureIdentity, EnemyHealthAndStability or PackMember."
            );

            Destroy(summonedObject);
            return false;
        }

        identity.SetFaction(Faction.Player);

        health.InitializeCurrentHp(creature.currentHp);

        packMember.AssignPackAnchor(playerFactionAnchor);

        // Subscribe to creature events.
        health.OnDied += HandleSummonedCreatureDied;
        health.OnHealingCompleted += HandleHealingCompleted;

        summonedItems[summonedSlotIndex] = creature;
        summonedObjects[summonedSlotIndex] = summonedObject;

        creature.isSummoned = true;

        backpackInventory.NotifyInventoryChanged();

        Debug.Log(
            $"[Summon] {identity.Species} summoned successfully. " +
            $"Backpack Slot: {backpackSlotIndex}, " +
            $"Summoned Slot: {summonedSlotIndex}, " +
            $"HP: {creature.currentHp}"
        );

        OnSummonedCreaturesChanged?.Invoke();

        return true;
    }

    // =========================================================
    // UNSUMMON
    // =========================================================

    public bool UnSummon(int slotIndex)
    {
        if (!IsValidSlot(slotIndex))
            return false;

        CreatureItem creature = summonedItems[slotIndex];
        GameObject summonedObject = summonedObjects[slotIndex];

        if (creature == null || summonedObject == null)
            return false;

        EnemyHealthAndStability health =
            summonedObject.GetComponent<EnemyHealthAndStability>();

        if (health == null || health.IsDead || health.IsCaptured)
            return false;

        // Save current HP before returning to Backpack.
        creature.currentHp = health.CurrentHp;

        // Remove event subscriptions.
        health.OnDied -= HandleSummonedCreatureDied;
        health.OnHealingCompleted -= HandleHealingCompleted;

        creature.isSummoned = false;

        summonedItems[slotIndex] = null;
        summonedObjects[slotIndex] = null;

        Destroy(summonedObject);

        backpackInventory.NotifyInventoryChanged();
        SaveSystem.Instance.SaveBackpack();

        Debug.Log(
            $"[UnSummon] {creature.data.name} returned to Backpack. " +
            $"HP: {creature.currentHp}"
        );

        OnSummonedCreaturesChanged?.Invoke();

        return true;
    }

    // =========================================================
    // HEAL
    // =========================================================

    public bool HealEnemy(int slotIndex)
    {
        if (!IsValidSlot(slotIndex))
            return false;

        CreatureItem creature = summonedItems[slotIndex];
        GameObject summonedObject = summonedObjects[slotIndex];

        if (creature == null || summonedObject == null)
            return false;

        EnemyHealthAndStability health =
            summonedObject.GetComponent<EnemyHealthAndStability>();

        if (health == null || health.IsDead || health.IsCaptured)
            return false;

        CreatureIdentity identity =
            summonedObject.GetComponent<CreatureIdentity>();

        if (identity == null || identity.Faction != Faction.Player)
            return false;

        if (health.CurrentHp >= health.MaxHp)
        {
            Debug.Log("[Heal] Creature already has full HP.");
            return false;
        }

        // Kiểm tra Healing Potion.
        if (!backpackInventory.HasPotion())
        {
            Debug.Log("[Heal] No Healing Potion available.");
            return false;
        }

        // Chỉ trừ Potion nếu Creature thực sự bắt đầu hồi máu.
        if (!health.Heal())
            return false;

        backpackInventory.UsePotion();

        // Lưu lượng HP hồi tức thì.
        creature.currentHp = health.CurrentHp;

        SaveSystem.Instance.SaveBackpack();

        Debug.Log(
            $"[Heal] {creature.data.name} started healing. " +
            $"Current HP: {creature.currentHp}/{health.MaxHp}"
        );

        OnSummonedCreaturesChanged?.Invoke();

        return true;
    }

    // =========================================================
    // HEALING COMPLETED EVENT
    // =========================================================

    private void HandleHealingCompleted(
        EnemyHealthAndStability healedCreature)
    {
        if (healedCreature == null)
            return;

        for (int i = 0; i < MaxSummonedSlots; i++)
        {
            if (summonedObjects[i] != healedCreature.gameObject)
                continue;

            CreatureItem creature = summonedItems[i];

            if (creature == null)
                return;

            // Update the saved CreatureItem HP.
            creature.currentHp = healedCreature.CurrentHp;

            // Save the final HP after healing over time.
            SaveSystem.Instance.SaveBackpack();

            Debug.Log(
                $"[Heal] Healing completed for {creature.data.name}. " +
                $"HP: {creature.currentHp}/{healedCreature.MaxHp}"
            );

            OnSummonedCreaturesChanged?.Invoke();

            return;
        }
    }

    // =========================================================
    // DEATH EVENT
    // =========================================================

    private void HandleSummonedCreatureDied(
        EnemyHealthAndStability deadCreature)
    {
        if (deadCreature == null)
            return;

        GameObject deadObject = deadCreature.gameObject;

        for (int i = 0; i < MaxSummonedSlots; i++)
        {
            if (summonedObjects[i] != deadObject)
                continue;

            CreatureItem creatureItem = summonedItems[i];

            Debug.Log(
                $"[SummonedCreatureManager] Summoned Slot {i} creature died."
            );

            // Remove event subscriptions.
            deadCreature.OnDied -= HandleSummonedCreatureDied;
            deadCreature.OnHealingCompleted -= HandleHealingCompleted;

            // Remove the exact CreatureItem from Backpack.
            if (creatureItem != null && backpackInventory != null)
            {
                bool removed =
                    backpackInventory.RemoveCreature(creatureItem);

                if (!removed)
                {
                    Debug.LogError(
                        "[SummonedCreatureManager] " +
                        "Failed to remove dead CreatureItem from Backpack."
                    );

                    creatureItem.isSummoned = false;
                }
            }

            // Release summoned slot.
            summonedItems[i] = null;
            summonedObjects[i] = null;

            Debug.Log(
                $"[SummonedCreatureManager] Summoned Slot {i} is now EMPTY."
            );

            OnSummonedCreaturesChanged?.Invoke();

            return;
        }

        Debug.LogWarning(
            "[SummonedCreatureManager] A creature died, " +
            "but it was not registered in the summoned slots."
        );
    }

    // =========================================================
    // GETTERS
    // =========================================================

    public CreatureItem GetSummonedCreature(int slotIndex)
    {
        if (!IsValidSlot(slotIndex))
            return null;

        return summonedItems[slotIndex];
    }

    public GameObject GetSummonedObject(int slotIndex)
    {
        if (!IsValidSlot(slotIndex))
            return null;

        return summonedObjects[slotIndex];
    }

    public int GetSummonedCurrentHp(int slotIndex)
    {
        if (!IsValidSlot(slotIndex))
            return 0;

        GameObject summonedObject = summonedObjects[slotIndex];

        if (summonedObject == null)
            return 0;

        EnemyHealthAndStability health =
            summonedObject.GetComponent<EnemyHealthAndStability>();

        return health != null ? health.CurrentHp : 0;
    }

    // =========================================================
    // SLOT HELPERS
    // =========================================================

    private bool IsValidSlot(int slotIndex)
    {
        return slotIndex >= 0 &&
               slotIndex < MaxSummonedSlots;
    }

    private int FindEmptySlot()
    {
        for (int i = 0; i < MaxSummonedSlots; i++)
        {
            if (summonedItems[i] == null &&
                summonedObjects[i] == null)
            {
                return i;
            }
        }

        return -1;
    }

    // =========================================================
    // DEBUG
    // =========================================================

    public void DebugSummonedCreatures()
    {
        Debug.Log("========== SUMMONED CREATURES ==========");

        for (int i = 0; i < MaxSummonedSlots; i++)
        {
            CreatureItem creature = summonedItems[i];
            GameObject summonedObject = summonedObjects[i];

            if (creature == null)
            {
                Debug.Log($"Summoned Slot {i}: EMPTY");
                continue;
            }

            CreatureIdentity identity = summonedObject != null ? summonedObject.GetComponent<CreatureIdentity>() : null;

            int currentHp = GetSummonedCurrentHp(i);

            string speciesName = identity != null ? identity.Species.ToString() : "Unknown";

            Debug.Log(
                $"Summoned Slot {i}: {speciesName} | " +
                $"HP: {currentHp} | " +
                $"Active: {summonedObject != null}"
            );
        }

        Debug.Log("========================================");
    }
    private void OnDestroy()
    {
        for (int i = 0; i < MaxSummonedSlots; i++)
        {
            if (summonedObjects[i] == null)
                continue;

            EnemyHealthAndStability health = summonedObjects[i].GetComponent<EnemyHealthAndStability>();

            if (health != null)
            {
                health.OnDied -= HandleSummonedCreatureDied;
                health.OnHealingCompleted -= HandleHealingCompleted;
            }
        }
    }
}

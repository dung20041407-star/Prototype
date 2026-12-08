using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BasicMaterialDropEntry
{
    public BasicMaterialType materialType;

    [Min(1)] public int minAmount = 1;
    [Min(1)] public int maxAmount = 2;
}

[Serializable]
public class AdvancedMaterialDropEntry
{
    public AdvancedMaterialSO materialData;

    [Range(0f, 1f)]
    public float dropChance = 0.1f;

    [Min(1)] public int minAmount = 1;
    [Min(1)] public int maxAmount = 1;
}

public class EnemyLootDropper : MonoBehaviour
{
    [Header("Pickup Prefabs")]
    [SerializeField] private BasicMaterialPickup basicPickupPrefab;
    [SerializeField] private AdvancedMaterialPickup advancedPickupPrefab;

    [Header("Basic Material Drops")]
    [SerializeField] private List<BasicMaterialDropEntry> basicDrops = new();

    [Header("Advanced Material Drops")]
    [SerializeField] private List<AdvancedMaterialDropEntry> advancedDrops = new();

    [Header("Drop Position")]
    [SerializeField] private Transform dropPoint;
    [SerializeField] private float dropScatterRadius = 0.35f;

    private bool hasDropped;

    public void DropLoot()
    {
        if (hasDropped)
            return;

        hasDropped = true;

        DropBasicMaterials();
        DropAdvancedMaterials();
    }

    private void DropBasicMaterials()
    {
        if (basicPickupPrefab == null)
            return;

        foreach (BasicMaterialDropEntry entry in basicDrops)
        {
            if (entry == null)
                continue;

            int amount = GetRandomAmount(
                entry.minAmount,
                entry.maxAmount
            );

            BasicMaterialPickup pickup = Instantiate(
                basicPickupPrefab,
                GetDropPosition(),
                Quaternion.identity
            );

            pickup.Initialize(entry.materialType,amount);
        }
    }

    private void DropAdvancedMaterials()
    {
        if (advancedPickupPrefab == null)
            return;

        foreach (AdvancedMaterialDropEntry entry in advancedDrops)
        {
            if (entry == null || entry.materialData == null)
                continue;

            if (entry.dropChance <= 0f ||
                UnityEngine.Random.value > entry.dropChance)
            {
                continue;
            }

            int amount = GetRandomAmount(
                entry.minAmount,
                entry.maxAmount
            );

            AdvancedMaterialPickup pickup = Instantiate(
                advancedPickupPrefab,
                GetDropPosition(),
                Quaternion.identity
            );

            pickup.Initialize(entry.materialData,amount);
        }
    }

    private int GetRandomAmount(int min, int max)
    {
        min = Mathf.Max(1, min);
        max = Mathf.Max(min, max);

        return UnityEngine.Random.Range(min, max + 1);
    }

    private Vector3 GetDropPosition()
    {
        Vector3 origin = dropPoint != null
            ? dropPoint.position
            : transform.position;

        Vector2 offset = UnityEngine.Random.insideUnitCircle * dropScatterRadius;

        return origin + new Vector3(offset.x, offset.y, 0f);
    }
}

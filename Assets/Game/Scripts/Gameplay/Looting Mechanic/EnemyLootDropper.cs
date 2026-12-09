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

    [Header("Drop Animation")]
    [SerializeField] private float dropDuration = 0.2f;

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

        Vector3 dropOrigin = dropPoint != null
            ? dropPoint.position
            : transform.position;

        foreach (BasicMaterialDropEntry entry in basicDrops)
        {
            if (entry == null)
                continue;

            int amount = GetRandomAmount(
                entry.minAmount,
                entry.maxAmount
            );

            Vector3 targetPosition = GetDropPosition(dropOrigin);

            BasicMaterialPickup pickup = Instantiate(
                basicPickupPrefab,
                dropOrigin,
                Quaternion.identity
            );

            pickup.Initialize(
                entry.materialType,
                amount,
                targetPosition,
                dropDuration
            );
        }
    }

    private void DropAdvancedMaterials()
    {
        if (advancedPickupPrefab == null)
            return;

        Vector3 dropOrigin = dropPoint != null
            ? dropPoint.position
            : transform.position;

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

            Vector3 targetPosition = GetDropPosition(dropOrigin);

            AdvancedMaterialPickup pickup = Instantiate(
                advancedPickupPrefab,
                dropOrigin,
                Quaternion.identity
            );

            pickup.Initialize(
                entry.materialData,
                amount,
                targetPosition,
                dropDuration
            );
        }
    }

    private int GetRandomAmount(int min, int max)
    {
        min = Mathf.Max(1, min);
        max = Mathf.Max(min, max);

        return UnityEngine.Random.Range(min, max + 1);
    }

    private Vector3 GetDropPosition(Vector3 origin)
    {
        Vector2 offset =
            UnityEngine.Random.insideUnitCircle * dropScatterRadius;

        return origin + new Vector3(offset.x, offset.y, 0f);
    }
}

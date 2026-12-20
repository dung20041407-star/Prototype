using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SpawnRegion : MonoBehaviour
{
    [Header("Region")]
    [SerializeField] private int priority;
    [SerializeField] private Collider2D regionCollider;

    [Header("Creature Spawn Table")]
    [SerializeField] private List<PackSpawnEntry> creatureEntries = new List<PackSpawnEntry>();

    public int Priority => priority;
    public IReadOnlyList<PackSpawnEntry> CreatureEntries => creatureEntries;

    private void Awake()
    {
        if (regionCollider == null)
            regionCollider = GetComponent<Collider2D>();
    }

    public bool ContainsPosition(Vector2 position)
    {
        if (!isActiveAndEnabled || regionCollider == null || !regionCollider.enabled)
            return false;

        return regionCollider.OverlapPoint(position);
    }

    public PackSpawnEntry GetRandomEntry()
    {
        float totalWeight = 0f;

        for (int i = 0; i < creatureEntries.Count; i++)
        {
            PackSpawnEntry entry = creatureEntries[i];

            if (entry != null && entry.IsValid())
                totalWeight += entry.spawnWeight;
        }

        if (totalWeight <= 0f)
            return null;

        float randomValue = Random.Range(0f, totalWeight);

        for (int i = 0; i < creatureEntries.Count; i++)
        {
            PackSpawnEntry entry = creatureEntries[i];

            if (entry == null || !entry.IsValid())
                continue;

            randomValue -= entry.spawnWeight;

            if (randomValue <= 0f)
                return entry;
        }

        // Fallback for floating-point edge cases.
        for (int i = creatureEntries.Count - 1; i >= 0; i--)
        {
            PackSpawnEntry entry = creatureEntries[i];

            if (entry != null && entry.IsValid())
                return entry;
        }

        return null;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (regionCollider == null)
            regionCollider = GetComponent<Collider2D>();

        for (int i = 0; i < creatureEntries.Count; i++)
        {
            PackSpawnEntry entry = creatureEntries[i];

            if (entry == null)
                continue;

            entry.minEnemyAmount = Mathf.Max(1, entry.minEnemyAmount);
            entry.maxEnemyAmount = Mathf.Max(entry.minEnemyAmount, entry.maxEnemyAmount);
            entry.spawnWeight = Mathf.Max(0f, entry.spawnWeight);
            entry.enemySpawnRadius = Mathf.Max(0f, entry.enemySpawnRadius);
        }
    }
#endif
}

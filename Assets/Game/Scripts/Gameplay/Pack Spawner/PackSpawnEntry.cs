using System;
using UnityEngine;

[Serializable]
public class PackSpawnEntry
{
    public GameObject enemyPrefab;
    [Min(0f)] public float spawnWeight = 1f;
    [Min(1)] public int minEnemyAmount = 1;
    [Min(1)] public int maxEnemyAmount = 1;
    [Min(0f)] public float enemySpawnRadius = 1.5f;

    public bool IsValid()
    {
        return enemyPrefab != null && spawnWeight > 0f && minEnemyAmount >= 1 && maxEnemyAmount >= minEnemyAmount && enemyPrefab.GetComponent<PackMember>() != null;
    }
}

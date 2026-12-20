using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldPackManager : MonoBehaviour
{
    [Serializable]
    private class ActivePack
    {
        public PackAnchor anchor;
        public GameObject wildPack;
        public Vector3 spawnPosition;
    }

    [Header("Pack Prefabs")]
    [SerializeField] private PackAnchor packAnchorPrefab;
    [SerializeField] private GameObject wildPackPrefab;

    private readonly List<SpawnRegion> spawnRegions = new List<SpawnRegion>();

    [Header("Spawn Interval")]
    [SerializeField] private bool spawnImmediatelyOnStart = true;
    [SerializeField, Min(0f)] private float minSpawnInterval = 10f;
    [SerializeField, Min(0f)] private float maxSpawnInterval = 25f;

    [Header("Spawn Distance From Player")]
    [SerializeField, Min(0f)] private float minSpawnDistance = 8f;
    [SerializeField, Min(0f)] private float maxSpawnDistance = 15f;
    [SerializeField, Min(1)] private int positionAttempts = 30;

    [Header("Active Pack Limits")]
    [SerializeField, Min(1)] private int maxActivePacks = 5;

    [Header("Spawn Position Validation")]
    [SerializeField] private LayerMask blockedSpawnLayers;
    [SerializeField, Min(0f)] private float spawnClearanceRadius = 0.5f;

    private readonly List<ActivePack> activePacks = new List<ActivePack>();
    private float spawnTimer;

    public int ActivePackCount => activePacks.Count;
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void Start()
    {
        FindSpawnRegions();

        if (spawnImmediatelyOnStart)
            TrySpawnPack();

        ScheduleNextSpawn();
    }

    private void Update()
    {
        CleanupMissingPacks();

        spawnTimer -= Time.deltaTime;

        if (spawnTimer > 0f)
            return;

        TrySpawnPack();
        ScheduleNextSpawn();
    }

    // =========================
    // SPAWN SCHEDULING
    // =========================
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindSpawnRegions();
    }

    private void FindSpawnRegions()
    {
        spawnRegions.Clear();

        SpawnRegion[] regions = FindObjectsByType<SpawnRegion>(
            FindObjectsSortMode.None
        );

        spawnRegions.AddRange(regions);

        Debug.Log(
            $"[WorldPackManager] Found {spawnRegions.Count} SpawnRegions."
        );
    }
    private void ScheduleNextSpawn()
    {
        float min = Mathf.Max(0f, minSpawnInterval);
        float max = Mathf.Max(min, maxSpawnInterval);

        spawnTimer = UnityEngine.Random.Range(min, max);
    }

    public void TrySpawnPack()
    {
        CleanupMissingPacks();

        if (activePacks.Count >= maxActivePacks)
            return;

        if (!ValidateManagerConfiguration())
            return;

        Vector2 playerPosition = transform.position;

        SpawnRegion region = GetCurrentRegion(playerPosition);

        if (region == null)
            return;

        PackSpawnEntry entry = region.GetRandomEntry();

        if (entry == null)
        {
            Debug.LogWarning(
                $"[WorldPackManager] Region '{region.name}' has no valid creature spawn entries.",
                region
            );
            return;
        }

        if (!TryFindSpawnPosition(region, out Vector3 spawnPosition))
        {
            Debug.LogWarning(
                $"[WorldPackManager] Could not find a valid spawn position in Region '{region.name}'.",
                region
            );
            return;
        }

        SpawnPack(region, entry, spawnPosition);
    }

    // =========================
    // REGION SELECTION
    // =========================

    private SpawnRegion GetCurrentRegion(Vector2 position)
    {
        SpawnRegion selectedRegion = null;

        for (int i = 0; i < spawnRegions.Count; i++)
        {
            SpawnRegion region = spawnRegions[i];

            if (region == null || !region.ContainsPosition(position))
                continue;

            if (selectedRegion == null || region.Priority > selectedRegion.Priority)
                selectedRegion = region;
        }

        return selectedRegion;
    }

    // =========================
    // SPAWN POSITION
    // =========================

    private bool TryFindSpawnPosition(SpawnRegion region, out Vector3 result)
    {
        result = Vector3.zero;

        float minDistance = Mathf.Max(0f, minSpawnDistance);
        float maxDistance = Mathf.Max(minDistance, maxSpawnDistance);
        Vector2 center = transform.position;

        for (int i = 0; i < positionAttempts; i++)
        {
            // Square-root distribution gives a more even distribution over the annulus area.
            float distance = Mathf.Sqrt(
                UnityEngine.Random.Range(
                    minDistance * minDistance,
                    maxDistance * maxDistance
                )
            );

            Vector2 direction = UnityEngine.Random.insideUnitCircle.normalized;

            if (direction.sqrMagnitude < 0.001f)
                direction = Vector2.right;

            Vector2 candidate = center + direction * distance;

            // Player and candidate must belong to the same selected region.
            if (!region.ContainsPosition(candidate))
                continue;

            if (IsSpawnPositionBlocked(candidate))
                continue;

            result = new Vector3(candidate.x, candidate.y, transform.position.z);
            return true;
        }

        return false;
    }

    private bool IsSpawnPositionBlocked(Vector2 position)
    {
        if (blockedSpawnLayers.value == 0 || spawnClearanceRadius <= 0f)
            return false;

        Collider2D hit = Physics2D.OverlapCircle(
            position,
            spawnClearanceRadius,
            blockedSpawnLayers
        );

        return hit != null;
    }

    // =========================
    // CREATE PACK
    // =========================

    private void SpawnPack(SpawnRegion region, PackSpawnEntry entry, Vector3 spawnPosition)
    {
        PackAnchor anchor = Instantiate(packAnchorPrefab, spawnPosition, Quaternion.identity);

        GameObject wildPack = Instantiate(wildPackPrefab, spawnPosition, Quaternion.identity);

        if (anchor == null || wildPack == null)
        {
            Debug.LogError("[WorldPackManager] Failed to create Pack objects.", this);

            if (anchor != null)
                Destroy(anchor.gameObject);

            if (wildPack != null)
                Destroy(wildPack);

            return;
        }

        ActivePack activePack = new ActivePack
        {
            anchor = anchor,
            wildPack = wildPack,
            spawnPosition = spawnPosition
        };

        activePacks.Add(activePack);

        anchor.OnBecameEmpty += HandlePackBecameEmpty;

        int minAmount = Mathf.Max(1, entry.minEnemyAmount);
        int maxAmount = Mathf.Max(minAmount, entry.maxEnemyAmount);
        int requestedAmount = UnityEngine.Random.Range(minAmount, maxAmount + 1);

        int spawnedAmount = 0;

        for (int i = 0; i < requestedAmount; i++)
        {
            if (anchor == null || wildPack == null)
                break;

            if (SpawnEnemy(entry, anchor, wildPack.transform, spawnPosition))
                spawnedAmount++;
        }

        if (spawnedAmount == 0)
        {
            RemoveAndDestroyPack(activePack);
            return;
        }
    }

    private bool SpawnEnemy(PackSpawnEntry entry,PackAnchor anchor, Transform wildPackParent,Vector3 packPosition)
    {
        Vector2 offset = UnityEngine.Random.insideUnitCircle * entry.enemySpawnRadius;

        Vector3 spawnPosition = packPosition +
            new Vector3(offset.x, offset.y, 0f);

        GameObject enemy = Instantiate(
            entry.enemyPrefab,
            spawnPosition,
            Quaternion.identity,
            wildPackParent
        );

        if (enemy == null)
            return false;

        PackMember member = enemy.GetComponent<PackMember>();

        if (member == null)
        {
            Debug.LogError(
                $"{enemy.name}: PackMember must be on the Enemy root GameObject.",
                enemy
            );

            Destroy(enemy);
            return false;
        }

        member.AssignPackAnchor(anchor);
        return true;
    }

    // =========================
    // PACK LIFECYCLE
    // =========================

    private void HandlePackBecameEmpty(PackAnchor emptyAnchor)
    {
        if (emptyAnchor == null)
            return;

        ActivePack matchingPack = null;

        for (int i = 0; i < activePacks.Count; i++)
        {
            if (activePacks[i] != null && activePacks[i].anchor == emptyAnchor)
            {
                matchingPack = activePacks[i];
                break;
            }
        }

        if (matchingPack == null)
            return;

        RemoveAndDestroyPack(matchingPack);
    }

    private void RemoveAndDestroyPack(ActivePack pack)
    {
        if (pack == null)
            return;

        if (pack.anchor != null)
        {
            pack.anchor.OnBecameEmpty -= HandlePackBecameEmpty;
            Destroy(pack.anchor.gameObject);
        }

        if (pack.wildPack != null)
            Destroy(pack.wildPack);

        activePacks.Remove(pack);
    }

    private void CleanupMissingPacks()
    {
        for (int i = activePacks.Count - 1; i >= 0; i--)
        {
            ActivePack pack = activePacks[i];

            if (pack == null)
            {
                activePacks.RemoveAt(i);
                continue;
            }

            if (pack.anchor == null || pack.wildPack == null)
            {
                if (pack.anchor != null)
                    pack.anchor.OnBecameEmpty -= HandlePackBecameEmpty;

                if (pack.anchor != null)
                    Destroy(pack.anchor.gameObject);

                if (pack.wildPack != null)
                    Destroy(pack.wildPack);

                activePacks.RemoveAt(i);
            }
        }
    }

    // =========================
    // VALIDATION / SETUP
    // =========================

    private bool ValidateManagerConfiguration()
    {
        if (packAnchorPrefab == null)
        {
            return false;
        }

        if (wildPackPrefab == null)
        {
            return false;
        }

        if (spawnRegions == null || spawnRegions.Count == 0)
        {
            Debug.Log("[WorldPackManager] No SpawnRegion found in the loaded Scene.", this);
            return false;
        }

        return true;
    }

    private void OnDestroy()
    {
        for (int i = 0; i < activePacks.Count; i++)
        {
            ActivePack pack = activePacks[i];

            if (pack != null && pack.anchor != null)
                pack.anchor.OnBecameEmpty -= HandlePackBecameEmpty;
        }

        activePacks.Clear();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        minSpawnInterval = Mathf.Max(0f, minSpawnInterval);
        maxSpawnInterval = Mathf.Max(minSpawnInterval, maxSpawnInterval);

        minSpawnDistance = Mathf.Max(0f, minSpawnDistance);
        maxSpawnDistance = Mathf.Max(minSpawnDistance, maxSpawnDistance);

        positionAttempts = Mathf.Max(1, positionAttempts);
        maxActivePacks = Mathf.Max(1, maxActivePacks);
        spawnClearanceRadius = Mathf.Max(0f, spawnClearanceRadius);
    }
#endif
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldPackManager : MonoBehaviour
{
    [Serializable]
    private class ActivePack
    {
        public PackRoot root;
        public PackAnchor anchor;
        public GameObject wildPack;
    }

    // =========================
    // PACK PREFABS
    // =========================

    [Header("Pack Prefabs")]
    [SerializeField] private PackAnchor packAnchorPrefab;
    [SerializeField] private GameObject wildPackPrefab;

    // =========================
    // SPAWN REGIONS
    // =========================

    private readonly List<SpawnRegion> spawnRegions =
        new List<SpawnRegion>();

    // =========================
    // SPAWN INTERVAL
    // =========================

    [Header("Spawn Interval")]
    [SerializeField] private bool spawnImmediatelyOnStart = true;

    [SerializeField, Min(0f)]
    private float minSpawnInterval = 10f;

    [SerializeField, Min(0f)]
    private float maxSpawnInterval = 25f;

    [Header("Spawn Area")]
    [SerializeField] private Camera spawnCamera;

    [SerializeField]
    private Vector2 minSpawnPadding = new Vector2(1f, 1f);

    [SerializeField]
    private Vector2 maxSpawnPadding = new Vector2(6f, 4f);

    [SerializeField, Min(1)]
    private int positionAttempts = 30;

    // =========================
    // DESPAWN DISTANCE
    // =========================

    [Header("Pack Despawn")]
    [SerializeField, Min(0f)]
    private float despawnDistance = 30f;

    // =========================
    // ACTIVE PACK LIMITS
    // =========================

    [Header("Active Pack Limits")]
    [SerializeField, Min(1)]
    private int maxActivePacks = 5;

    // =========================
    // SPAWN POSITION VALIDATION
    // =========================

    [Header("Spawn Position Validation")]
    [SerializeField]
    private LayerMask blockedSpawnLayers;

    [SerializeField, Min(0f)]
    private float spawnClearanceRadius = 0.5f;

    // =========================
    // RUNTIME DATA
    // =========================

    private readonly List<ActivePack> activePacks =
        new List<ActivePack>();

    private float spawnTimer;

    public int ActivePackCount => activePacks.Count;

    // =========================
    // UNITY LIFECYCLE
    // =========================

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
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

    private void OnDestroy()
    {
        for (int i = 0; i < activePacks.Count; i++)
        {
            ActivePack pack = activePacks[i];

            if (pack != null && pack.anchor != null)
            {
                pack.anchor.OnBecameEmpty -= HandlePackBecameEmpty;
            }
        }

        activePacks.Clear();
    }

    // =========================
    // SCENE MANAGEMENT
    // =========================

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        FindSpawnRegions();
    }

    private void OnSceneUnloaded(Scene scene)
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

    // =========================
    // SPAWN SCHEDULING
    // =========================

    private void ScheduleNextSpawn()
    {
        float min = Mathf.Max(0f, minSpawnInterval);
        float max = Mathf.Max(min, maxSpawnInterval);

        spawnTimer = UnityEngine.Random.Range(min, max);
    }

    // =========================
    // SPAWN PACK
    // =========================

    public void TrySpawnPack()
    {
        CleanupMissingPacks();

        // Do not spawn if active pack limit has been reached.
        if (activePacks.Count >= maxActivePacks)
            return;

        if (!ValidateManagerConfiguration())
            return;

        Vector2 playerPosition = transform.position;

        // Find the Region containing the Player.
        SpawnRegion region = GetCurrentRegion(playerPosition);

        if (region == null)
            return;

        // Select a Creature entry using its spawn weight.
        PackSpawnEntry entry = region.GetRandomEntry();

        if (entry == null)
        {
            Debug.LogWarning(
                $"[WorldPackManager] Region '{region.name}' has no valid creature spawn entries.",
                region
            );

            return;
        }

        // Find a valid spawn position around the Player.
        if (!TryFindSpawnPosition(
            region,
            entry.enemySpawnRadius,
            out Vector3 spawnPosition))
        {
            Debug.LogWarning(
                $"[WorldPackManager] Could not find a valid " +
                $"spawn position in Region '{region.name}'.",
                region
            );

            return;
        }

        SpawnPack(entry, spawnPosition);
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

            if (selectedRegion == null ||
                region.Priority > selectedRegion.Priority)
            {
                selectedRegion = region;
            }
        }

        return selectedRegion;
    }

    // =========================
    // SPAWN POSITION
    // =========================

    private bool TryFindSpawnPosition(
    SpawnRegion region,
    float enemySpawnRadius,
    out Vector3 result
)
    {
        result = Vector3.zero;

        Camera cam = spawnCamera != null
            ? spawnCamera
            : Camera.main;

        if (cam == null || !cam.orthographic)
            return false;

        // Calculate the visible camera half-extents.
        float cameraHalfHeight = cam.orthographicSize;

        float cameraHalfWidth =
            cameraHalfHeight * cam.aspect;

        Vector2 cameraHalfSize = new Vector2(
            cameraHalfWidth,
            cameraHalfHeight
        );

        // Account for Creatures spawning around the anchor.
        float radius = Mathf.Max(0f, enemySpawnRadius);

        Vector2 innerHalfSize =
            cameraHalfSize +
            minSpawnPadding +
            Vector2.one * radius;

        Vector2 outerHalfSize =
            cameraHalfSize + maxSpawnPadding;

        if (outerHalfSize.x <= innerHalfSize.x ||
            outerHalfSize.y <= innerHalfSize.y)
        {
            Debug.LogWarning(
                "[WorldPackManager] Spawn area is too small.",
                this
            );

            return false;
        }

        // Use the actual camera center so that camera damping
        // does not cause Creatures to spawn on screen.
        Vector2 center = cam.transform.position;

        for (int i = 0; i < positionAttempts; i++)
        {
            Vector2 offset = new Vector2(
                UnityEngine.Random.Range(
                    -outerHalfSize.x,
                    outerHalfSize.x
                ),
                UnityEngine.Random.Range(
                    -outerHalfSize.y,
                    outerHalfSize.y
                )
            );

            // Reject positions inside the inner rectangle.
            if (Mathf.Abs(offset.x) < innerHalfSize.x &&
                Mathf.Abs(offset.y) < innerHalfSize.y)
            {
                continue;
            }

            Vector2 candidate = center + offset;

            // The position must belong to the current Region.
            if (!region.ContainsPosition(candidate))
                continue;

            // The position must not overlap blocked objects.
            if (IsSpawnPositionBlocked(candidate))
                continue;

            result = new Vector3(
                candidate.x,
                candidate.y,
                transform.position.z
            );

            return true;
        }

        return false;
    }

    private bool IsSpawnPositionBlocked(Vector2 position)
    {
        if (blockedSpawnLayers.value == 0 ||
            spawnClearanceRadius <= 0f)
        {
            return false;
        }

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

    private void SpawnPack(
        PackSpawnEntry entry,
        Vector3 spawnPosition
    )
    {
        // Create Pack Root at Scene Root.
        GameObject rootObject = new GameObject("Pack Root");

        rootObject.transform.position = spawnPosition;

        // Add the PackRoot component.
        PackRoot root = rootObject.AddComponent<PackRoot>();

        root.Initialize(transform, despawnDistance, spawnCamera, minSpawnPadding);

        // Create Pack Anchor as a child of Pack Root.
        PackAnchor anchor = Instantiate(
            packAnchorPrefab,
            spawnPosition,
            Quaternion.identity,
            rootObject.transform
        );

        // Create Wild Pack as a child of Pack Root.
        GameObject wildPack = Instantiate(
            wildPackPrefab,
            spawnPosition,
            Quaternion.identity,
            rootObject.transform
        );

        if (root == null || anchor == null || wildPack == null)
        {
            Debug.LogError(
                "[WorldPackManager] Failed to create Pack objects.",
                this
            );

            if (rootObject != null)
                Destroy(rootObject);

            return;
        }

        // Store Pack references.
        ActivePack activePack = new ActivePack
        {
            root = root,
            anchor = anchor,
            wildPack = wildPack
        };

        activePacks.Add(activePack);

        // Listen for the Pack becoming empty.
        anchor.OnBecameEmpty += HandlePackBecameEmpty;

        // Determine random Creature amount.
        int minAmount = Mathf.Max(1, entry.minEnemyAmount);

        int maxAmount = Mathf.Max(
            minAmount,
            entry.maxEnemyAmount
        );

        int requestedAmount = UnityEngine.Random.Range(
            minAmount,
            maxAmount + 1
        );

        int spawnedAmount = 0;

        // Spawn Creatures inside Wild Pack.
        for (int i = 0; i < requestedAmount; i++)
        {
            if (root == null ||
                anchor == null ||
                wildPack == null)
            {
                break;
            }

            if (SpawnEnemy(
                entry,
                anchor,
                wildPack.transform,
                spawnPosition
            ))
            {
                spawnedAmount++;
            }
        }

        // Remove the Pack if no Creature was successfully spawned.
        if (spawnedAmount == 0)
        {
            RemoveAndDestroyPack(activePack);
        }
    }

    // =========================
    // SPAWN ENEMY
    // =========================

    private bool SpawnEnemy(
        PackSpawnEntry entry,
        PackAnchor anchor,
        Transform wildPackParent,
        Vector3 packPosition
    )
    {
        if (entry == null ||
            entry.enemyPrefab == null ||
            anchor == null ||
            wildPackParent == null)
        {
            return false;
        }

        float radius = Mathf.Max(0f, entry.enemySpawnRadius);

        Vector2 offset =
            UnityEngine.Random.insideUnitCircle * radius;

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

        // Assign the shared Pack Anchor to this Creature.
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
            ActivePack pack = activePacks[i];

            if (pack != null && pack.anchor == emptyAnchor)
            {
                matchingPack = pack;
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

        // Stop listening to the Anchor event.
        if (pack.anchor != null)
        {
            pack.anchor.OnBecameEmpty -= HandlePackBecameEmpty;
        }

        // Destroy Pack Root and its entire hierarchy.
        if (pack.root != null)
        {
            Destroy(pack.root.gameObject);
        }
        else
        {
            // Fallback if Pack Root has already been destroyed.
            if (pack.anchor != null)
                Destroy(pack.anchor.gameObject);

            if (pack.wildPack != null)
                Destroy(pack.wildPack);
        }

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

            // A Pack is invalid if any of its main objects is missing.
            if (pack.root == null ||
                pack.anchor == null ||
                pack.wildPack == null)
            {
                RemoveAndDestroyPack(pack);
            }
        }
    }

    // =========================
    // VALIDATION
    // =========================

    private bool ValidateManagerConfiguration()
    {
        if (packAnchorPrefab == null)
        {
            Debug.LogError(
                "[WorldPackManager] PackAnchor Prefab is missing.",
                this
            );

            return false;
        }

        if (wildPackPrefab == null)
        {
            Debug.LogError(
                "[WorldPackManager] WildPack Prefab is missing.",
                this
            );

            return false;
        }

        if (spawnRegions.Count == 0)
        {
            Debug.LogWarning(
                "[WorldPackManager] No SpawnRegion found in the loaded Scene.",
                this
            );

            return false;
        }

        return true;
    }

    // =========================
    // EDITOR VALIDATION
    // =========================

#if UNITY_EDITOR
    private void OnValidate()
    {
        minSpawnInterval = Mathf.Max(
            0f,
            minSpawnInterval
        );

        maxSpawnInterval = Mathf.Max(
            minSpawnInterval,
            maxSpawnInterval
        );

        minSpawnPadding.x = Mathf.Max(
            0f,
            minSpawnPadding.x
        );

        minSpawnPadding.y = Mathf.Max(
            0f,
            minSpawnPadding.y
        );

        maxSpawnPadding.x = Mathf.Max(
            minSpawnPadding.x + 0.1f,
            maxSpawnPadding.x
        );

        maxSpawnPadding.y = Mathf.Max(
            minSpawnPadding.y + 0.1f,
            maxSpawnPadding.y
        );

        positionAttempts = Mathf.Max(
            1,
            positionAttempts
        );

        despawnDistance = Mathf.Max(
            0f,
            despawnDistance
        );

        maxActivePacks = Mathf.Max(
            1,
            maxActivePacks
        );

        spawnClearanceRadius = Mathf.Max(
            0f,
            spawnClearanceRadius
        );
    }
#endif
}
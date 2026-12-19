using System.Collections;
using UnityEngine;

public class PackSpawner : MonoBehaviour
{
    [Header("Pack Prefabs")]
    [SerializeField] private PackAnchor packAnchorPrefab;
    [SerializeField] private GameObject wildPackPrefab;
    [SerializeField] private GameObject enemyPrefab;

    [Header("Enemy Amount")]
    [SerializeField, Min(1)] private int minEnemyAmount = 3;
    [SerializeField, Min(1)] private int maxEnemyAmount = 5;

    [Header("Spawn Position")]
    [SerializeField, Min(0f)] private float enemySpawnRadius = 0.5f;

    [Header("Respawn")]
    [SerializeField, Min(0f)] private float respawnDelay = 30f;

    private PackAnchor currentPackAnchor;
    private GameObject currentWildPack;

    private Coroutine respawnCoroutine;

    private bool hasActivePack;
    private bool isEndingPack;

    public PackAnchor CurrentPackAnchor => currentPackAnchor;
    public GameObject CurrentWildPack => currentWildPack;

    public bool HasActivePack => hasActivePack;

    private void Start()
    {
        SpawnPack();
    }

    private void Update()
    {
        // Kiểm tra trường hợp Anchor hoặc WildPack
        // bị Destroy từ bên ngoài.
        if (!hasActivePack || isEndingPack)
            return;

        if (currentPackAnchor == null ||
            currentWildPack == null)
        {
            Debug.LogWarning(
                "[PackSpawner] Pack objects disappeared!",
                this
            );

            EndCurrentPack();
        }
    }

    // =========================
    // SPAWN PACK
    // =========================

    public void SpawnPack()
    {
        if (hasActivePack ||
            currentPackAnchor != null ||
            currentWildPack != null)
        {
            return;
        }

        if (!ValidateConfiguration())
            return;

        Vector3 spawnPosition = transform.position;
        Quaternion spawnRotation = transform.rotation;

        // Hai GameObject cha được tạo tại cùng tọa độ.
        currentPackAnchor = Instantiate(
            packAnchorPrefab,
            spawnPosition,
            spawnRotation
        );

        currentWildPack = Instantiate(
            wildPackPrefab,
            spawnPosition,
            spawnRotation
        );

        if (currentPackAnchor == null ||
            currentWildPack == null)
        {
            Debug.LogError(
                "[PackSpawner] Failed to create Pack objects!",
                this
            );

            CleanupFailedPack();
            return;
        }

        // Đăng ký nhận thông báo trước khi tạo Enemy.
        currentPackAnchor.OnBecameEmpty += HandlePackBecameEmpty;

        hasActivePack = true;
        isEndingPack = false;

        int minAmount = Mathf.Max(1, minEnemyAmount);
        int maxAmount = Mathf.Max(minAmount, maxEnemyAmount);

        // Random số lượng Enemy, bao gồm cả giá trị Max.
        int enemyAmount = Random.Range(
            minAmount,
            maxAmount + 1
        );

        int spawnedAmount = 0;

        for (int i = 0; i < enemyAmount; i++)
        {
            SpawnEnemy();

            if (currentPackAnchor != null &&
                currentPackAnchor.MemberCount > spawnedAmount)
            {
                spawnedAmount = currentPackAnchor.MemberCount;
            }
        }

        if (spawnedAmount == 0)
        {
            Debug.LogError(
                "[PackSpawner] No Enemy was successfully registered!",
                this
            );

            CleanupFailedPack();
            return;
        }

        Debug.Log(
            $"[PackSpawner] Spawned Pack: {name} | " +
            $"Enemy Amount: {spawnedAmount}/{enemyAmount}",
            this
        );
    }

    private void SpawnEnemy()
    {
        if (currentWildPack == null ||
            currentPackAnchor == null)
        {
            return;
        }

        // Random vị trí bên trong vùng spawn quanh Spawner.
        Vector2 randomOffset =
            Random.insideUnitCircle * enemySpawnRadius;

        Vector3 spawnPosition = transform.position +
            new Vector3(randomOffset.x, randomOffset.y, 0f);

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPosition,
            transform.rotation,
            currentWildPack.transform
        );

        if (enemy == null)
            return;

        // PackMember phải nằm trên GameObject gốc của Enemy.
        PackMember member = enemy.GetComponent<PackMember>();

        if (member == null)
        {
            Debug.LogError(
                $"{enemy.name}: PackMember component not found on Enemy root!",
                enemy
            );

            Destroy(enemy);
            return;
        }

        // Gán PackAnchor tương ứng.
        member.AssignPackAnchor(currentPackAnchor);
    }

    // =========================
    // VALIDATION
    // =========================

    private bool ValidateConfiguration()
    {
        if (packAnchorPrefab == null)
        {
            Debug.LogError(
                "[PackSpawner] PackAnchor Prefab is missing!",
                this
            );

            return false;
        }

        if (wildPackPrefab == null)
        {
            Debug.LogError(
                "[PackSpawner] WildPack Prefab is missing!",
                this
            );

            return false;
        }

        if (enemyPrefab == null)
        {
            Debug.LogError(
                "[PackSpawner] Enemy Prefab is missing!",
                this
            );

            return false;
        }

        if (enemyPrefab.GetComponent<PackMember>() == null)
        {
            Debug.LogError(
                "[PackSpawner] Enemy Prefab must have PackMember " +
                "on its root GameObject!",
                enemyPrefab
            );

            return false;
        }

        return true;
    }

    // =========================
    // PACK EMPTY
    // =========================

    private void HandlePackBecameEmpty(PackAnchor emptyAnchor)
    {
        if (emptyAnchor != currentPackAnchor)
            return;

        Debug.Log(
            $"[PackSpawner] Pack {name} has no remaining members.",
            this
        );

        EndCurrentPack();
    }

    private void EndCurrentPack()
    {
        if (isEndingPack)
            return;

        isEndingPack = true;
        hasActivePack = false;

        // Ngừng nhận event từ Anchor cũ.
        if (currentPackAnchor != null)
        {
            currentPackAnchor.OnBecameEmpty -= HandlePackBecameEmpty;
        }

        // Hủy WildPack.
        if (currentWildPack != null)
        {
            Destroy(currentWildPack);
        }

        // Hủy PackAnchor.
        if (currentPackAnchor != null)
        {
            Destroy(currentPackAnchor.gameObject);
        }

        currentWildPack = null;
        currentPackAnchor = null;

        // Bắt đầu chờ Respawn.
        if (isActiveAndEnabled)
        {
            respawnCoroutine = StartCoroutine(RespawnAfterDelay());
        }
    }

    // =========================
    // RESPAWN
    // =========================

    private IEnumerator RespawnAfterDelay()
    {
        // Đợi một frame để Unity hoàn thành Destroy
        // các GameObject của Pack cũ.
        yield return null;

        if (respawnDelay > 0f)
        {
            yield return new WaitForSeconds(respawnDelay);
        }

        respawnCoroutine = null;
        isEndingPack = false;

        SpawnPack();
    }

    // =========================
    // CLEANUP
    // =========================

    private void CleanupFailedPack()
    {
        if (currentPackAnchor != null)
        {
            currentPackAnchor.OnBecameEmpty -= HandlePackBecameEmpty;

            Destroy(currentPackAnchor.gameObject);
        }

        if (currentWildPack != null)
            Destroy(currentWildPack);

        currentPackAnchor = null;
        currentWildPack = null;

        hasActivePack = false;
        isEndingPack = false;
    }

    private void OnDestroy()
    {
        if (currentPackAnchor != null)
        {
            currentPackAnchor.OnBecameEmpty -= HandlePackBecameEmpty;
        }
    }
}

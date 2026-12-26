using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [Header("Scene Names")]
    [SerializeField] private string homeSceneName = "Home";
    [SerializeField] private string map1SceneName = "WorldScene1";

    [Header("Player Settings")]
    [SerializeField] private string playerTag = "Player";

    private string previousSceneName;
    private string targetSpawnPointID;

    public bool IsLoading { get; private set; }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void LoadHomeScene()
    {
        LoadScene(homeSceneName);
    }

    public void LoadMap1()
    {
        LoadScene(map1SceneName);
    }

    public void LoadScene(string sceneName)
    {
        LoadScene(sceneName, null);
    }

    public void LoadScene(
        string sceneName,
        string spawnPointID
    )
    {
        if (IsLoading)
            return;

        if (string.IsNullOrWhiteSpace(sceneName))
            return;

        if (sceneName == SceneManager.GetActiveScene().name)
            return;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"[SceneLoader] Scene '{sceneName}' cannot be loaded. " +
                "Check the Build Profiles scene list."
            );

            return;
        }

        // Remember the Scene the Player is leaving.
        previousSceneName =
            SceneManager.GetActiveScene().name;

        // Remember the exact Spawn Point destination.
        targetSpawnPointID = spawnPointID;

        IsLoading = true;

        SceneManager.LoadScene(sceneName);
    }

    // =========================
    // SCENE LOADED
    // =========================

    private void OnSceneLoaded(
        Scene scene,
        LoadSceneMode mode
    )
    {
        if (mode != LoadSceneMode.Single)
            return;

        IsLoading = true;

        StartCoroutine(SetPlayerPosition(scene));
    }

    private IEnumerator SetPlayerPosition(Scene scene)
    {
        // Wait one frame for Scene objects to initialize.
        yield return null;

        GameObject player =
            GameObject.FindGameObjectWithTag(playerTag);

        if (player == null)
        {
            Debug.LogError("[SceneLoader] Player not found.");

            ClearLoadingData();

            yield break;
        }

        PlayerSpawnPoint spawnPoint = FindSpawnPoint(
            scene,
            previousSceneName,
            targetSpawnPointID
        );

        if (spawnPoint == null)
        {
            Debug.LogWarning(
                $"[SceneLoader] No suitable PlayerSpawnPoint " +
                $"found in '{scene.name}'."
            );

            ClearLoadingData();

            yield break;
        }

        Vector3 spawnPosition = spawnPoint.SpawnPosition;

        // Move Player to the selected Spawn Point.
        player.transform.position = spawnPosition;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.position = spawnPosition;
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log(
            $"[SceneLoader] Player entered '{scene.name}' " +
            $"from '{previousSceneName}' " +
            $"at Spawn Point '{spawnPoint.SpawnPointID}'."
        );

        ClearLoadingData();
    }

    private void ClearLoadingData()
    {
        targetSpawnPointID = null;
        previousSceneName = null;

        IsLoading = false;
    }

    // =========================
    // SPAWN POINT SELECTION
    // =========================

    private PlayerSpawnPoint FindSpawnPoint(
        Scene targetScene,
        string arrivalFrom,
        string requestedSpawnPointID
    )
    {
        PlayerSpawnPoint[] spawnPoints =
            FindObjectsByType<PlayerSpawnPoint>(
                FindObjectsSortMode.None
            );

        PlayerSpawnPoint exactSpawnPoint = null;
        PlayerSpawnPoint arrivalSpawnPoint = null;
        PlayerSpawnPoint defaultSpawnPoint = null;

        int exactMatchCount = 0;
        int arrivalMatchCount = 0;
        int defaultMatchCount = 0;

        foreach (PlayerSpawnPoint spawnPoint in spawnPoints)
        {
            if (spawnPoint == null)
                continue;

            if (spawnPoint.gameObject.scene != targetScene)
                continue;

            // Priority 1: Exact Spawn Point ID.
            if (!string.IsNullOrWhiteSpace(requestedSpawnPointID) &&
                spawnPoint.SpawnPointID == requestedSpawnPointID)
            {
                exactSpawnPoint = spawnPoint;
                exactMatchCount++;
            }

            // Priority 2: Previous Scene.
            if (!string.IsNullOrWhiteSpace(arrivalFrom) &&
                spawnPoint.ArrivalFromSceneName == arrivalFrom)
            {
                arrivalSpawnPoint = spawnPoint;
                arrivalMatchCount++;
            }

            // Priority 3: Default Spawn Point.
            if (spawnPoint.IsDefaultSpawnPoint)
            {
                defaultSpawnPoint = spawnPoint;
                defaultMatchCount++;
            }
        }

        // An explicit Spawn Point ID was requested.
        if (!string.IsNullOrWhiteSpace(requestedSpawnPointID))
        {
            if (exactMatchCount == 1)
                return exactSpawnPoint;

            if (exactMatchCount > 1)
            {
                Debug.LogError(
                    $"[SceneLoader] Duplicate Spawn Point ID " +
                    $"'{requestedSpawnPointID}' in '{targetScene.name}'."
                );
            }
            else
            {
                Debug.LogWarning(
                    $"[SceneLoader] Spawn Point ID " +
                    $"'{requestedSpawnPointID}' was not found " +
                    $"in '{targetScene.name}'."
                );
            }

            // Use the default Spawn Point as a safe fallback.
            return defaultMatchCount == 1
                ? defaultSpawnPoint
                : null;
        }

        // No specific ID was requested.
        if (arrivalMatchCount == 1)
            return arrivalSpawnPoint;

        if (arrivalMatchCount > 1)
        {
            Debug.LogWarning(
                $"[SceneLoader] Multiple Spawn Points match " +
                $"the previous Scene '{arrivalFrom}'."
            );
        }

        if (defaultMatchCount > 1)
        {
            Debug.LogWarning(
                $"[SceneLoader] Multiple default Spawn Points " +
                $"found in '{targetScene.name}'."
            );

            return null;
        }

        return defaultSpawnPoint;
    }
}

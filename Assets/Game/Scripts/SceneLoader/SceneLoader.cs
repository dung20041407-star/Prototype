using System;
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
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.digit0Key.wasPressedThisFrame)
            LoadHomeScene();

        if (Keyboard.current.digit9Key.wasPressedThisFrame)
            LoadMap1();
    }

    // =========================
    // SCENE LOADING
    // =========================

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
        if (string.IsNullOrEmpty(sceneName))
            return;

        if (sceneName == SceneManager.GetActiveScene().name)
            return;

        // Remember the Scene the Player is leaving.
        previousSceneName = SceneManager.GetActiveScene().name;

        SceneManager.LoadScene(sceneName);
    }

    // =========================
    // SCENE LOADED
    // =========================

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(SetPlayerPosition(scene));
    }

    private IEnumerator SetPlayerPosition(Scene scene)
    {
        // Wait one frame for Scene objects to initialize.
        yield return null;

        GameObject player = GameObject.FindGameObjectWithTag(playerTag);

        if (player == null)
        {
            Debug.LogError("[SceneLoader] Player not found.");
            yield break;
        }

        PlayerSpawnPoint spawnPoint = FindSpawnPoint(
            scene,
            previousSceneName
        );

        if (spawnPoint == null)
        {
            Debug.LogWarning(
                $"[SceneLoader] No suitable PlayerSpawnPoint found in '{scene.name}'."
            );

            yield break;
        }

        // Move Player to the selected Spawn Point.
        Vector3 spawnPosition = spawnPoint.transform.position;

        player.transform.position = spawnPosition;

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.position = spawnPosition;
            rb.linearVelocity = Vector2.zero;
        }

        Debug.Log(
            $"[SceneLoader] Player entered '{scene.name}' " +
            $"from '{previousSceneName}' at {spawnPosition}."
        );
    }

    // =========================
    // SPAWN POINT SELECTION
    // =========================

    private PlayerSpawnPoint FindSpawnPoint(
        Scene targetScene,
        string arrivalFrom
    )
    {
        PlayerSpawnPoint[] spawnPoints =
            FindObjectsByType<PlayerSpawnPoint>(
                FindObjectsSortMode.None
            );

        PlayerSpawnPoint defaultSpawnPoint = null;

        foreach (PlayerSpawnPoint spawnPoint in spawnPoints)
        {
            if (spawnPoint == null)
                continue;

            // Only consider Spawn Points belonging to the loaded Scene.
            if (spawnPoint.gameObject.scene != targetScene)
                continue;

            // Prefer the Spawn Point matching the previous Scene.
            if (!string.IsNullOrEmpty(arrivalFrom) &&
                spawnPoint.ArrivalFromSceneName == arrivalFrom)
            {
                return spawnPoint;
            }

            // Remember the default Spawn Point as a fallback.
            if (spawnPoint.IsDefaultSpawnPoint)
                defaultSpawnPoint = spawnPoint;
        }

        return defaultSpawnPoint;
    }
}

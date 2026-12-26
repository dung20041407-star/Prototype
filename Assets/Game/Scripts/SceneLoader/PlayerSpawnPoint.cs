using UnityEngine;

public class PlayerSpawnPoint : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private string spawnPointID;
    [SerializeField] private string arrivalFromSceneName;

    [Header("Default Spawn")]
    [SerializeField] private bool isDefaultSpawnPoint;

    [Header("Arrival Position")]
    [SerializeField] private Transform arrivalPoint;

    [Header("Teleport Settings")]
    [SerializeField] private string targetSceneName;
    [SerializeField] private string targetSpawnPointID;

    [Header("Automatic Teleport")]
    [SerializeField] private bool teleportOnEnter = false;
    [SerializeField] private string playerTag = "Player";

    public string SpawnPointID => spawnPointID;

    public string ArrivalFromSceneName =>
        arrivalFromSceneName;

    public bool IsDefaultSpawnPoint =>
        isDefaultSpawnPoint;

    public Vector3 SpawnPosition =>
        arrivalPoint != null
            ? arrivalPoint.position
            : transform.position;

    // =========================
    // TELEPORT
    // =========================

    public void Teleport()
    {
        if (SceneLoader.Instance == null)
        {
            Debug.LogWarning(
                "[PlayerSpawnPoint] SceneLoader not found.",
                this
            );

            return;
        }

        if (string.IsNullOrWhiteSpace(targetSceneName))
        {
            Debug.LogWarning(
                "[PlayerSpawnPoint] Target Scene Name is missing.",
                this
            );

            return;
        }

        SceneLoader.Instance.LoadScene(
            targetSceneName,
            targetSpawnPointID
        );
    }

    // =========================
    // AUTOMATIC TELEPORT
    // =========================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!teleportOnEnter)
            return;

        if (SceneLoader.Instance == null ||
            SceneLoader.Instance.IsLoading)
        {
            return;
        }

        GameObject enteringObject =
            other.attachedRigidbody != null
                ? other.attachedRigidbody.gameObject
                : other.gameObject;

        if (!enteringObject.CompareTag(playerTag))
            return;

        Teleport();
    }
}

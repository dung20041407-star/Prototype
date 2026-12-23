using UnityEngine;

public class PlayerSpawnPoint : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private string arrivalFromSceneName;

    [Header("Default Spawn")]
    [SerializeField] private bool isDefaultSpawnPoint;

    public string ArrivalFromSceneName => arrivalFromSceneName;
    public bool IsDefaultSpawnPoint => isDefaultSpawnPoint;
}

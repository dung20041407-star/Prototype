using UnityEngine;

public class EnemyColliderManager : MonoBehaviour
{
    [SerializeField] private Collider2D detectionCollider;

    public void DisableDetection()
    {
        detectionCollider.enabled = false;
    }
}

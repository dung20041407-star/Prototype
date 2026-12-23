using UnityEngine;

public class PackRoot : MonoBehaviour
{
    private Transform player;
    private PackAnchor packAnchor;

    private float despawnDistance;
    private bool isInitialized;

    public void Initialize(Transform playerTransform, float distance)
    {
        if (playerTransform == null)
        {
            Debug.LogError("[PackRoot] Player Transform is missing.", this);
            Destroy(gameObject);
            return;
        }

        player = playerTransform;
        despawnDistance = Mathf.Max(0f, distance);

        isInitialized = true;
    }

    private void Start()
    {
        packAnchor = GetComponentInChildren<PackAnchor>();
    }

    private void Update()
    {
        if (!isInitialized)
            return;

        if (player == null)
        {
            Destroy(gameObject);
            return;
        }

        // Track the current Pack Anchor position.
        Vector3 packPosition = packAnchor != null
            ? packAnchor.transform.position
            : transform.position;

        float sqrDistance =
            ((Vector2)player.position - (Vector2)packPosition).sqrMagnitude;

        if (sqrDistance >= despawnDistance * despawnDistance)
        {
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class PackRoot : MonoBehaviour
{
    private Transform player;
    private CreatureIdentity playerIdentity;
    private PackAnchor packAnchor;

    private Camera spawnCamera;

    private Vector2 minSpawnPadding;
    private float despawnDistance;

    private bool isInitialized;

    // =========================
    // INITIALIZATION
    // =========================

    public void Initialize(
        Transform playerTransform,
        float distance,
        Camera camera,
        Vector2 padding
    )
    {
        if (playerTransform == null)
        {
            Debug.LogError(
                "[PackRoot] Player Transform is missing.",
                this
            );

            Destroy(gameObject);
            return;
        }

        player = playerTransform;

        playerIdentity =
            player.GetComponentInParent<CreatureIdentity>();

        despawnDistance = Mathf.Max(0f, distance);

        spawnCamera = camera;

        minSpawnPadding = new Vector2(
            Mathf.Max(0f, padding.x),
            Mathf.Max(0f, padding.y)
        );

        isInitialized = true;
    }

    private void Start()
    {
        packAnchor = GetComponentInChildren<PackAnchor>();
    }

    // =========================
    // DESPAWN CHECK
    // =========================

    private void Update()
    {
        if (!isInitialized)
            return;

        if (player == null)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 packPosition = packAnchor != null
            ? packAnchor.transform.position
            : transform.position;

        float sqrDistance =
            ((Vector2)player.position -
             (Vector2)packPosition).sqrMagnitude;

        // Condition 1:
        // The Pack Anchor must exceed despawn distance.
        if (sqrDistance <
            despawnDistance * despawnDistance)
        {
            return;
        }

        // Condition 2:
        // No member can be targeting the Player.
        if (IsAnyMemberTargetingPlayer())
            return;

        // Condition 3:
        // Every member must be outside the minimum spawn area.
        if (!AreAllMembersOutsideMinSpawnArea())
            return;

        Destroy(gameObject);
    }

    // =========================
    // PACK COMBAT CHECK
    // =========================

    private bool IsAnyMemberTargetingPlayer()
    {
        if (packAnchor == null || player == null)
            return false;

        foreach (PackMember member in packAnchor.Members)
        {
            if (member == null)
                continue;

            EnemyTargeting targeting =
                member.GetComponent<EnemyTargeting>();

            if (targeting == null)
                continue;

            CreatureIdentity target =
                targeting.CurrentTarget;

            if (target == null)
                continue;

            if (playerIdentity != null &&
                target == playerIdentity)
            {
                return true;
            }

            if (target.transform == player ||
                target.transform.IsChildOf(player) ||
                player.IsChildOf(target.transform))
            {
                return true;
            }
        }

        return false;
    }

    // =========================
    // MIN SPAWN AREA CHECK
    // =========================

    private bool AreAllMembersOutsideMinSpawnArea()
    {
        if (packAnchor == null)
            return true;

        Camera cam = spawnCamera != null
            ? spawnCamera
            : Camera.main;

        // Do not despawn if the visible area cannot be determined.
        if (cam == null || !cam.orthographic)
            return false;

        float cameraHalfHeight =
            cam.orthographicSize;

        float cameraHalfWidth =
            cameraHalfHeight * cam.aspect;

        Vector2 minHalfSize = new Vector2(
            cameraHalfWidth + minSpawnPadding.x,
            cameraHalfHeight + minSpawnPadding.y
        );

        Vector2 center = cam.transform.position;

        foreach (PackMember member in packAnchor.Members)
        {
            if (member == null)
                continue;

            Vector2 offset =
                (Vector2)member.transform.position - center;

            bool isInsideMinSpawnArea =
                Mathf.Abs(offset.x) <= minHalfSize.x &&
                Mathf.Abs(offset.y) <= minHalfSize.y;

            // Keep the Pack alive if at least one member
            // is still inside the protected area.
            if (isInsideMinSpawnArea)
                return false;
        }

        return true;
    }
}
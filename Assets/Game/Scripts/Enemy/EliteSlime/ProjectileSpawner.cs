using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EliteSlimeMovement movement;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject projectilePrefab;

    [Header("Spawner Local Position")]
    [SerializeField] private Vector3 facingRightLocalPosition;
    [SerializeField] private Vector3 facingLeftLocalPosition;

    [Header("Projectile Settings")]
    [SerializeField] private float projectileSpeed = 6f;
    [SerializeField] private bool rotateTowardsDirection = true;

    [Header("Projectile Spread")]
    [SerializeField, Range(0f, 45f)]
    private float projectileSpreadAngle = 5f;

    [SerializeField, Range(-45f, 45f)]
    private float projectileSpreadOffsetRight = 0f;

    [SerializeField, Range(-45f, 45f)]
    private float projectileSpreadOffsetLeft = 0f;

    private void Awake()
    {
        if (movement == null)
            movement = GetComponentInParent<EliteSlimeMovement>();

        if (spriteRenderer == null && movement != null)
            spriteRenderer = movement.GetComponentInChildren<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        UpdateSpawnerPosition();
    }

    private void UpdateSpawnerPosition()
    {
        if (movement == null || spriteRenderer == null)
            return;

        Vector3 localPosition = spriteRenderer.flipX
            ? facingLeftLocalPosition
            : facingRightLocalPosition;

        transform.position = movement.transform.TransformPoint(localPosition);
    }

    public void FireProjectile()
    {
        if (movement == null || projectilePrefab == null)
            return;

        CreatureIdentity target = movement.CurrentTarget;

        if (target == null)
            return;

        UpdateSpawnerPosition();

        Vector2 spawnPosition = transform.position;
        Vector2 targetPosition = target.TargetPosition;

        Vector2 direction = targetPosition - spawnPosition;

        if (direction.sqrMagnitude <= 0.0001f)
            return;

        direction.Normalize();

        // Chọn Spread Offset theo hướng quay của Elite Slime.
        float spreadOffset = spriteRenderer != null && spriteRenderer.flipX
            ? projectileSpreadOffsetLeft
            : projectileSpreadOffsetRight;

        // Random spread quanh Offset tương ứng.
        float randomSpread = spreadOffset +
            Random.Range(
                -projectileSpreadAngle,
                projectileSpreadAngle
            );

        direction = Quaternion.Euler(
            0f,
            0f,
            randomSpread
        ) * direction;

        // Xoay hình ảnh theo hướng bay thực tế.
        Quaternion rotation = Quaternion.identity;

        if (rotateTowardsDirection)
        {
            float angle = Mathf.Atan2(
                direction.y,
                direction.x
            ) * Mathf.Rad2Deg;

            rotation = Quaternion.Euler(0f, 0f, angle);
        }

        GameObject projectile = Instantiate(
            projectilePrefab,
            spawnPosition,
            rotation
        );

        CreatureProjectile creatureProjectile =
            projectile.GetComponent<CreatureProjectile>();

        if (creatureProjectile == null)
        {
            Destroy(projectile);
            return;
        }

        creatureProjectile.Initialize(
            movement.Identity,
            target
        );

        Rigidbody2D projectileRb =
            projectile.GetComponent<Rigidbody2D>();

        if (projectileRb == null)
        {
            Destroy(projectile);
            return;
        }

        projectileRb.linearVelocity = direction * projectileSpeed;
    }
}
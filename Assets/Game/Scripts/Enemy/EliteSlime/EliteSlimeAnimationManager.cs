using UnityEngine;

public class EliteSlimeAnimationManager : CreatureAnimationManagerBase
{
    [SerializeField] private EliteSlimeMovement movement;
    [SerializeField] private ProjectileSpawner projectileSpawner;

    protected override CreatureMovementBase Movement => movement;

    private static readonly int IsAttacking1 = Animator.StringToHash("isAttacking1");
    private static readonly int IsAttacking2 = Animator.StringToHash("isAttacking2");
    private static readonly int IsAttacking3 = Animator.StringToHash("isAttacking3");

    protected override void Awake()
    {
        base.Awake();

        if (movement == null)
            movement = GetComponent<EliteSlimeMovement>();
    }

    // Animator Parameters

    protected override void UpdateAttackAnimation()
    {
        animator.SetBool(IsAttacking1, movement.IsAttacking1);
        animator.SetBool(IsAttacking2, movement.IsAttacking2);
        animator.SetBool(IsAttacking3, movement.IsAttacking3);
    }

    // Chase Movement Events

    // EliteSlime's Movement accepts both Chase and ChaseAgain.
    // Keep the original state guard on each Animation Event.
    public override void OnChaseMovementStart()
    {
        if (!movement.IsChasing)
            return;

        base.OnChaseMovementStart();
    }

    public override void OnChaseMovementEnd()
    {
        if (!movement.IsChasing)
            return;

        base.OnChaseMovementEnd();
    }

    // Chase Again Movement Events

    public void OnChaseAgainMovementStart()
    {
        if (!movement.IsChasingAgain)
            return;

        movement.BeginChaseMovement();
    }

    public void OnChaseAgainMovementEnd()
    {
        if (!movement.IsChasingAgain)
            return;

        movement.EndChaseMovement();
    }

    // Attack 1 Movement Events

    public void OnAttack1MovementStart()
    {
        movement.BeginAttack1Movement();
    }

    public void OnAttack1MovementEnd()
    {
        movement.EndAttack1Movement();
    }

    // Attack Hitbox Events

    public void BeginAttack1Hitbox()
    {
        movement.BeginAttack1Hitbox();
    }

    public void EndAttack1Hitbox()
    {
        movement.EndAttack1Hitbox();
    }

    public void BeginAttack2Hitbox()
    {
        movement.BeginAttack2Hitbox();
    }

    public void EndAttack2Hitbox()
    {
        movement.EndAttack2Hitbox();
    }

    // Projectile Events

    public void FireProjectile()
    {
        if (projectileSpawner == null)
        {
            Debug.LogWarning(
                "ProjectileSpawner not found!",
                this
            );

            return;
        }

        projectileSpawner.FireProjectile();
    }
}

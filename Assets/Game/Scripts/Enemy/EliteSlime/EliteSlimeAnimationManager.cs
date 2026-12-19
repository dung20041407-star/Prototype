using UnityEngine;

public class EliteSlimeAnimationManager : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private EliteSlimeMovement movement;
    [SerializeField] private ProjectileSpawner projectileSpawner;

    private static readonly int IsIdle = Animator.StringToHash("isIdle");
    private static readonly int IsWalking = Animator.StringToHash("isWalking");
    private static readonly int IsWalkingRepeat = Animator.StringToHash("isWalkingRepeat");
    private static readonly int IsChasing = Animator.StringToHash("isChasing");
    private static readonly int IsChasingAgain = Animator.StringToHash("isChasingAgain");
    private static readonly int IsReadyToAttack = Animator.StringToHash("isReadyToAttack");
    private static readonly int IsAttacking1 = Animator.StringToHash("isAttacking1");
    private static readonly int IsAttacking2 = Animator.StringToHash("isAttacking2");
    private static readonly int IsAttacking3 = Animator.StringToHash("isAttacking3");
    private static readonly int IsReturning = Animator.StringToHash("isReturning");

    private static readonly int Dead = Animator.StringToHash("Dead");
    private static readonly int Knockdown = Animator.StringToHash("Knockdown");

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (movement == null)
            movement = GetComponent<EliteSlimeMovement>();
    }

    private void Update()
    {
        UpdateMovementAnimation();
    }

    private void UpdateMovementAnimation()
    {
        if (animator == null || movement == null)
            return;

        animator.SetBool(IsIdle, movement.IsIdle);
        animator.SetBool(IsWalking, movement.IsWalking);
        animator.SetBool(IsWalkingRepeat, movement.IsWalkingRepeat);

        animator.SetBool(IsChasing, movement.IsChasing);
        animator.SetBool(IsChasingAgain, movement.IsChasingAgain);

        animator.SetBool(IsReadyToAttack, movement.IsReadyToAttack);
        animator.SetBool(IsAttacking1, movement.IsAttacking1);
        animator.SetBool(IsAttacking2, movement.IsAttacking2);
        animator.SetBool(IsAttacking3, movement.IsAttacking3);

        animator.SetBool(IsReturning, movement.IsReturning);
    }

    // =========================
    // ANIMATION FINISHED
    // =========================

    public void OnAnimationFinished()
    {
        movement.SetAnimationFinished(true);
    }

    // =========================
    // DEATH & KNOCKDOWN
    // =========================

    public void PlayDeadAnimation()
    {
        animator.SetTrigger(Dead);
    }

    public void PlayKnockdownAnimation()
    {
        animator.SetTrigger(Knockdown);
    }

    // =========================
    // WALK MOVEMENT EVENTS
    // =========================

    public void OnWalkMovementStart()
    {
        movement.BeginWalkMovement();
    }

    public void OnWalkMovementEnd()
    {
        movement.EndWalkMovement();
    }

    // =========================
    // CHASE MOVEMENT EVENTS
    // =========================

    public void OnChaseMovementStart()
    {
        if (!movement.IsChasing)
            return;

        movement.BeginChaseMovement();
    }

    public void OnChaseMovementEnd()
    {
        if (!movement.IsChasing)
            return;

        movement.EndChaseMovement();
    }

    // =========================
    // CHASE AGAIN MOVEMENT EVENTS
    // =========================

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

    // =========================
    // ATTACK 1 MOVEMENT EVENTS
    // =========================

    public void OnAttack1MovementStart()
    {
        movement.BeginAttack1Movement();
    }

    public void OnAttack1MovementEnd()
    {
        movement.EndAttack1Movement();
    }

    // =========================
    // ATTACK HITBOX EVENTS
    // =========================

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

    // =========================
    // RETURN MOVEMENT EVENTS
    // =========================

    public void OnReturnMovementStart()
    {
        movement.BeginReturnMovement();
    }

    public void OnReturnMovementEnd()
    {
        movement.EndReturnMovement();
    }
}
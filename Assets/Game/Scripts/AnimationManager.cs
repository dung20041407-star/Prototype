using UnityEngine;

public class AnimationManager : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Movement movement;
    [SerializeField] private AttackHitbox attackHitbox;
    [SerializeField] private PlayerStats playerStats;

    private static readonly int IsIdle = Animator.StringToHash("isIdle");
    private static readonly int IsWalking = Animator.StringToHash("isWalking");
    private static readonly int IsRunning = Animator.StringToHash("isRunning");
    private static readonly int IsDashing = Animator.StringToHash("isDashing");
    private static readonly int IsResting = Animator.StringToHash("isResting");
    private static readonly int IsHealing = Animator.StringToHash("isHealing");
    private static readonly int IsRestToIdle = Animator.StringToHash("isRestToIdle");
    private static readonly int IsAttacking1 = Animator.StringToHash("isAttacking1");
    private static readonly int IsAttacking2 = Animator.StringToHash("isAttacking2");
    private static readonly int IsAttacking3 = Animator.StringToHash("isAttacking3");
    private static readonly int IsAttacking4 = Animator.StringToHash("isAttacking4");
    private static readonly int IsAttacking5 = Animator.StringToHash("isAttacking5");
    private static readonly int IsKnockbacking = Animator.StringToHash("isKnockbacking");

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (movement == null)
            movement = GetComponentInParent<Movement>();

        if (playerStats == null)
            playerStats = GetComponentInParent<PlayerStats>();
    }

    private void Update()
    {
        UpdateMovementAnimation();
        UpdateAttackAnimation();
    }

    private void UpdateMovementAnimation()
    {
        animator.SetBool(IsKnockbacking, movement.IsKnockbacking);

        if (movement.IsKnockbacking)
        {
            SetMovementAnimation();
            animator.SetBool(IsHealing, false);
            animator.SetBool(IsRestToIdle, false);
            return;
        }

        if (movement.IsAttacking)
        {
            SetMovementAnimation();
            return;
        }

        if (movement.IsDashing)
        {
            SetMovementAnimation(dashing: true);
            return;
        }

        if (movement.IsHealing)
        {
            SetMovementAnimation();
            animator.SetBool(IsHealing, true);
            return;
        }

        animator.SetBool(IsHealing, false);

        if (movement.IsRestToIdle)
        {
            SetMovementAnimation();
            animator.SetBool(IsRestToIdle, true);
            return;
        }

        animator.SetBool(IsRestToIdle, false);

        if (movement.IsResting)
        {
            SetMovementAnimation(resting: true);
            return;
        }

        if (!movement.IsMoving)
        {
            SetMovementAnimation(idle: true);
            return;
        }

        if (movement.IsMovingFast)
        {
            SetMovementAnimation(running: true);
            return;
        }

        SetMovementAnimation(walking: true);
    }

    private void UpdateAttackAnimation()
    {
        animator.SetBool(IsAttacking1, movement.IsAttacking1);
        animator.SetBool(IsAttacking2, movement.IsAttacking2);
        animator.SetBool(IsAttacking3, movement.IsAttacking3);
        animator.SetBool(IsAttacking4, movement.IsAttacking4);
        animator.SetBool(IsAttacking5, movement.IsAttacking5);
    }

    private void SetMovementAnimation(
        bool idle = false,
        bool walking = false,
        bool running = false,
        bool dashing = false,
        bool resting = false)
    {
        animator.SetBool(IsIdle, idle);
        animator.SetBool(IsWalking, walking);
        animator.SetBool(IsRunning, running);
        animator.SetBool(IsDashing, dashing);
        animator.SetBool(IsResting, resting);
    }

    public void OnAttackAnimationFinished()
    {
        movement.SetAttackAnimationFinished(true);
    }

    public void OnAttackPhaseFinished()
    {
        movement.SetAttackPhaseFinished(true);
    }

    public void EnableAttackHitbox()
    {
        attackHitbox.StartAttack(
            Mathf.RoundToInt(playerStats.HpDamage * movement.CurrentDamageScale),
            Mathf.RoundToInt(playerStats.StabilityDamage * movement.CurrentDamageScale),
            movement.EquipmentManager.currentWeaponState
        );
    }

    public void DisableAttackHitbox()
    {
        attackHitbox.EndAttack();
    }

    public void OnRestToIdleAnimationFinished()
    {
        movement.SetRestToIdleAnimationFinished(true);
    }

    public void OnHealAnimationFinished()
    {
        movement.SetHealAnimationFinished(true);
    }

    public void ApplyHeal()
    {
        movement.ApplyHeal();
    }

    public void StopKnockbackMovement()
    {
        movement.StopKnockbackMovement();
    }

    public void OnKnockbackAnimationFinished()
    {
        movement.SetKnockbackAnimationFinished(true);
    }
}


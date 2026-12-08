using UnityEngine;

public class SlimeAnimationManager : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SlimeMovement movement;

    private static readonly int IsIdle = Animator.StringToHash("isIdle");
    private static readonly int IsWalking = Animator.StringToHash("isWalking");
    private static readonly int IsWalkingRepeat = Animator.StringToHash("isWalkingRepeat");
    private static readonly int Dead = Animator.StringToHash("Dead"); 
    private static readonly int Knockdown = Animator.StringToHash("Knockdown");
    private static readonly int IsChasing = Animator.StringToHash("isChasing");
    private static readonly int IsChasingAgain = Animator.StringToHash("isChasingAgain");
    private static readonly int IsReadyToAttack = Animator.StringToHash("isReadyToAttack");
    private static readonly int IsAttacking1 = Animator.StringToHash("isAttacking1");
    private static readonly int IsAttacking2 = Animator.StringToHash("isAttacking2");
    private static readonly int IsRepositioning = Animator.StringToHash("isRepositioning");
    private static readonly int IsReturning = Animator.StringToHash("isReturning");
    private static readonly int IsReturningAgain = Animator.StringToHash("isReturningAgain");

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void Update()
    {
        UpdateMovementAnimation();
    }

    private void UpdateMovementAnimation()
    {
        SetMovementAnimation(
            idle: movement.IsIdle,
            walking: movement.IsWalking,
            walkingRepeat: movement.IsWalkingRepeat,
            chasing: movement.IsChasing,
            chasingAgain: movement.IsChasingAgain,
            readyToAttack: movement.IsReadyToAttack,
            attacking1: movement.IsAttacking1,
            attacking2: movement.IsAttacking2,
            repositioning: movement.IsRepositioning,
            returning: movement.IsReturning,
            returningAgain: movement.IsReturningAgain
        );
    }

    private void SetMovementAnimation(
    bool idle = false,
    bool walking = false,
    bool walkingRepeat = false,
    bool chasing = false,
    bool chasingAgain = false,
    bool readyToAttack = false,
    bool attacking1 = false,
    bool attacking2 = false,
    bool repositioning = false,
    bool returning = false,
    bool returningAgain = false)
    {
        animator.SetBool(IsIdle, idle);
        animator.SetBool(IsWalking, walking);
        animator.SetBool(IsWalkingRepeat, walkingRepeat);

        animator.SetBool(IsChasing, chasing);
        animator.SetBool(IsChasingAgain, chasingAgain);

        animator.SetBool(IsReadyToAttack, readyToAttack);
        animator.SetBool(IsAttacking1, attacking1);
        animator.SetBool(IsAttacking2, attacking2);
        animator.SetBool(IsRepositioning, repositioning);
        animator.SetBool(IsReturning, returning);
        animator.SetBool(IsReturningAgain, returningAgain);
    }
    public void OnAnimationFinished()
    {
        movement.SetAnimationFinished(true);
    }
    public void PlayDeadAnimation()
    {
        animator.SetTrigger(Dead);
    }
    public void PlayKnockdownAnimation()
    {
        animator.SetTrigger(Knockdown);
    }
    public void OnAttack1MovementStart()
    {
        movement.BeginAttack1Movement();
    }

    public void OnAttack1MovementEnd()
    {
        movement.EndAttack1Movement();
    }
    public void OnWalkMovementStart()
    {
        movement.BeginWalkMovement();
    }

    public void OnWalkMovementEnd()
    {
        movement.EndWalkMovement();
    }
    public void OnWalkRepeatMovementStart()
    {
        movement.BeginWalkRepeatMovement();
    }

    public void OnWalkRepeatMovementEnd()
    {
        movement.EndWalkRepeatMovement();
    }
    public void OnChaseMovementStart()
    {
        movement.BeginChaseMovement();
    }

    public void OnChaseMovementEnd()
    {
        movement.EndChaseMovement();
    }
    public void OnChaseAgainMovementStart()
    {
        movement.BeginChaseAgainMovement();
    }

    public void OnChaseAgainMovementEnd()
    {
        movement.EndChaseAgainMovement();
    }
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
    public void OnRepositionMovementStart()
    {
        movement.BeginRepositionMovement();
    }

    public void OnRepositionMovementEnd()
    {
        movement.EndRepositionMovement();
    }
    public void OnReturnMovementStart()
    {
        movement.BeginReturnMovement();
    }

    public void OnReturnMovementEnd()
    {
        movement.EndReturnMovement();
    }

    public void OnReturnAgainMovementStart()
    {
        movement.BeginReturnAgainMovement();
    }

    public void OnReturnAgainMovementEnd()
    {
        movement.EndReturnAgainMovement();
    }
}

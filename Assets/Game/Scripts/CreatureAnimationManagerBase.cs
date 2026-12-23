using UnityEngine;

/// <summary>
/// Updates the Animator parameters shared by creatures and forwards common
/// Animation Events to their Movement. Each creature owns its special events.
/// </summary>
public abstract class CreatureAnimationManagerBase : MonoBehaviour
{
    [SerializeField] protected Animator animator;

    // Keep concrete Movement references in the subclasses' Inspectors.
    protected abstract CreatureMovementBase Movement { get; }

    private static readonly int IsIdle = Animator.StringToHash("isIdle");
    private static readonly int IsWalking = Animator.StringToHash("isWalking");
    private static readonly int IsWalkingRepeat = Animator.StringToHash("isWalkingRepeat");
    private static readonly int IsChasing = Animator.StringToHash("isChasing");
    private static readonly int IsChasingAgain = Animator.StringToHash("isChasingAgain");
    private static readonly int IsReadyToAttack = Animator.StringToHash("isReadyToAttack");
    private static readonly int IsReturning = Animator.StringToHash("isReturning");
    private static readonly int Dead = Animator.StringToHash("Dead");
    private static readonly int Knockdown = Animator.StringToHash("Knockdown");

    protected virtual void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    protected virtual void Update()
    {
        if (animator == null || Movement == null)
            return;

        UpdateMovementAnimation();
    }

    // Animator Parameters

    // The common parameters follow the Slime/EliteSlime Animator convention.
    // A creature with a different Animator layout can override this method.
    protected virtual void UpdateMovementAnimation()
    {
        animator.SetBool(IsIdle, Movement.IsIdle);
        animator.SetBool(IsWalking, Movement.IsWalking);
        animator.SetBool(IsWalkingRepeat, Movement.IsWalkingRepeat);

        animator.SetBool(IsChasing, Movement.IsChasing);
        animator.SetBool(IsChasingAgain, Movement.IsChasingAgain);
        animator.SetBool(IsReadyToAttack, Movement.IsReadyToAttack);

        UpdateAttackAnimation();
        UpdateReturnAnimation();
    }

    protected virtual void UpdateAttackAnimation()
    {
    }

    protected virtual void UpdateReturnAnimation()
    {
        animator.SetBool(IsReturning, Movement.IsReturning);
    }

    // Animation Finished

    public void OnAnimationFinished()
    {
        Movement.SetAnimationFinished(true);
    }

    // Death & Knockdown

    public void PlayDeadAnimation()
    {
        animator.SetTrigger(Dead);
    }

    public void PlayKnockdownAnimation()
    {
        animator.SetTrigger(Knockdown);
    }

    // Walk Movement Events

    public void OnWalkMovementStart()
    {
        Movement.BeginWalkMovement();
    }

    public void OnWalkMovementEnd()
    {
        Movement.EndWalkMovement();
    }

    // Chase Movement Events

    public virtual void OnChaseMovementStart()
    {
        Movement.BeginChaseMovement();
    }

    public virtual void OnChaseMovementEnd()
    {
        Movement.EndChaseMovement();
    }

    // Return Movement Events

    public void OnReturnMovementStart()
    {
        Movement.BeginReturnMovement();
    }

    public void OnReturnMovementEnd()
    {
        Movement.EndReturnMovement();
    }
}
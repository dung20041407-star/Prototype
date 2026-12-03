using UnityEngine;

public class SlimeAnimationManager : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private SlimeMovement movement;

    private static readonly int IsIdle = Animator.StringToHash("isIdle");
    private static readonly int IsWalking = Animator.StringToHash("isWalking");
    private static readonly int IsWalkingRepeat = Animator.StringToHash("isWalkingRepeat");
    private static readonly int Dead = Animator.StringToHash("Dead");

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
            walkingRepeat: movement.IsWalkingRepeat
        );
    }

    private void SetMovementAnimation(
    bool idle = false,
    bool walking = false,
    bool walkingRepeat = false)
    {
        animator.SetBool(IsIdle, idle);
        animator.SetBool(IsWalking, walking);
        animator.SetBool(IsWalkingRepeat, walkingRepeat);
    }
    public void OnAnimationFinished()
    {
        movement.SetAnimationFinished(true);
    }
    public void PlayDeadAnimation()
    {
        animator.SetTrigger(Dead);
    }
}

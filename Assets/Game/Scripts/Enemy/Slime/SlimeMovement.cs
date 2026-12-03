using UnityEngine;

public class SlimeMovement : MonoBehaviour
{
    [SerializeField] private StateManager stateManager;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float moveSpeed = 0.6f;

    private SlimeIdleState idleState;
    private SlimeWalkState walkState;
    private SlimeWalkRepeatState walkRepeatState;

    public bool IsIdle => stateManager.CurrentState == idleState;
    public bool IsWalking => stateManager.CurrentState == walkState;
    public bool IsWalkingRepeat => stateManager.CurrentState == walkRepeatState;
    public bool IsAnimationFinished { get; private set; }

    private void Awake()
    {
        idleState = new SlimeIdleState(this);
        walkState = new SlimeWalkState(this);
        walkRepeatState = new SlimeWalkRepeatState(this);

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        stateManager.ChangeState(idleState);
    }

    public void ToIdle()
    {
        stateManager.ChangeState(idleState);
    }

    public void ToWalk()
    {
        stateManager.ChangeState(walkState);
    }
    public void ToWalkRepeat()
    {
        stateManager.ChangeState(walkRepeatState);
    }

    public void SetAnimationFinished(bool value)
    {
        IsAnimationFinished = value;
    }

    public void Move(Vector2 direction)
    {
        rb.linearVelocity = direction * moveSpeed;

        if (direction.x != 0)
            spriteRenderer.flipX = direction.x < 0;
    }

    public void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }
}
using UnityEngine;

public class SlimeMovement : MonoBehaviour, IEnemyDeath, IEnemyKnockdown
{
    [SerializeField] private StateManager stateManager;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private float moveSpeed = 0.6f;
    [SerializeField] private float chaseSpeed = 1f;
    [SerializeField] private SlimeAnimationManager slimeAnimationManager;
    [SerializeField] private GameObject enemyRoot;
    [SerializeField] private EnemyTargeting enemyTargeting;
    [Header("Chase")]
    [SerializeField] private float attackRange = 0.8f;
    [Header("Attack 1")]
    [SerializeField] private float attack1JumpSpeed = 1.2f;
    [SerializeField] private float minAttack1Cooldown = 3f;
    [SerializeField] private float maxAttack1Cooldown = 5f;
    [Header("Attack Range")]
    [SerializeField] private float attack2Range = 0.5f;
    public float CurrentAttackRange => IsAttack1CooldownReady ? attackRange : attack2Range;
    [SerializeField] private SlimeAttackHitbox slimeAttackHitbox;
    [SerializeField] private SlimeAttackHitbox slimeAttack2Hitbox;
    private Vector3 attack2HitboxRootLocalPosition;
    private float nextAttack1Time;
    public bool IsAttack1CooldownReady => Time.time >= nextAttack1Time;

    private bool isAnimationMovementActive;
    public bool IsAnimationMovementActive => isAnimationMovementActive;

    public GameObject EnemyRoot => enemyRoot;

    private SlimeIdleState idleState;
    private SlimeWalkState walkState;
    private SlimeWalkRepeatState walkRepeatState;
    private SlimeDeathState deathState;
    private SlimeKnockdownState knockdownState;
    private SlimeChaseState chaseState;
    private SlimeChaseAgainState chaseAgainState;
    private SlimeAttackState attackState;
    private SlimeAttack2State attack2State;
    private SlimeReadyToAttackState readyToAttackState;

    public bool IsIdle => stateManager.CurrentState == idleState;
    public bool IsWalking => stateManager.CurrentState == walkState;
    public bool IsWalkingRepeat => stateManager.CurrentState == walkRepeatState;
    public bool IsChasing => stateManager.CurrentState == chaseState;
    public bool IsChasingAgain => stateManager.CurrentState == chaseAgainState;
    public bool IsAttacking => stateManager.CurrentState == attackState;
    public bool IsReadyToAttack => stateManager.CurrentState == readyToAttackState;
    public bool IsAttacking1 => stateManager.CurrentState == attackState;
    public bool IsAttacking2 => stateManager.CurrentState == attack2State;
    public bool IsAnimationFinished { get; private set; }
    public CreatureIdentity CurrentTarget => enemyTargeting != null ? enemyTargeting.CurrentTarget : null;

    private void Awake()
    {
        if (enemyTargeting == null)
            enemyTargeting = GetComponentInParent<EnemyTargeting>();
        if (slimeAttackHitbox == null && enemyRoot != null)
        {
            slimeAttackHitbox = enemyRoot.GetComponentInChildren<SlimeAttackHitbox>(true);
        }
        Transform rootTransform = enemyRoot != null
            ? enemyRoot.transform
            : transform;

        if (slimeAttack2Hitbox != null)
        {
            attack2HitboxRootLocalPosition =
                rootTransform.InverseTransformPoint(
                    slimeAttack2Hitbox.transform.position
                );
        }
        idleState = new SlimeIdleState(this);
        walkState = new SlimeWalkState(this);
        walkRepeatState = new SlimeWalkRepeatState(this);
        deathState = new SlimeDeathState(this);
        knockdownState = new SlimeKnockdownState(this);
        chaseState = new SlimeChaseState(this);
        chaseAgainState = new SlimeChaseAgainState(this);
        attackState = new SlimeAttackState(this);
        attack2State = new SlimeAttack2State(this);
        readyToAttackState = new SlimeReadyToAttackState(this);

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
        ChangeState(idleState);
    }

    public void ToWalk()
    {
        ChangeState(walkState);
    }

    public void ToWalkRepeat()
    {
        ChangeState(walkRepeatState);
    }

    public void ToDeath()
    {
        ChangeState(deathState);
    }

    public void ToKnockdown()
    {
        ChangeState(knockdownState);
    }

    public void ToChase()
    {
        ChangeState(chaseState);
    }

    public void ToChaseAgain()
    {
        ChangeState(chaseAgainState);
    }

    public void ToAttack()
    {
        ChangeState(attackState);
    }
    public void ToAttack2()
    {
        ChangeState(attack2State);
    }

    public void ToReadyToAttack()
    {
        ChangeState(readyToAttackState);
    }
    public void PlayDeadAnimation()
    {
        slimeAnimationManager.PlayDeadAnimation();
    }
    public void PlayKnockdownAnimation()
    {
        slimeAnimationManager.PlayKnockdownAnimation();
    }
    public void SetAnimationFinished(bool value)
    {
        IsAnimationFinished = value;
    }

    public void Move(Vector2 direction)
    {
        rb.linearVelocity = direction.normalized * moveSpeed;

        SetFacingDirection(direction.x);
    }

    public void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }
    public void Die()
    {
        ToDeath();
    }
    public void KnockDown()
    {
        ToKnockdown();
    }

    public bool IsTargetInAttackRange(CreatureIdentity target)
    {
        if (target == null)
            return false;

        float distance = Vector2.Distance(
            rb.position,
            target.transform.position
        );

        return distance <= CurrentAttackRange;
    }
    public bool IsTargetInAttack1Range(CreatureIdentity target)
    {
        if (target == null)
            return false;

        float distance = Vector2.Distance(
            rb.position,
            target.transform.position
        );

        return distance <= attackRange;
    }

    public bool IsTargetInAttack2Range(CreatureIdentity target)
    {
        if (target == null)
            return false;

        float distance = Vector2.Distance(
            rb.position,
            target.transform.position
        );

        return distance <= attack2Range;
    }

    public void Chase(CreatureIdentity target)
    {
        if (target == null)
        {
            StopMovement();
            return;
        }

        Vector2 direction = (Vector2)target.transform.position - rb.position;

        rb.linearVelocity = direction.normalized * chaseSpeed;

        SetFacingDirection(direction.x);
    }
    private void ChangeState(IState newState)
    {
        if (stateManager.CurrentState == newState)
            return;

        isAnimationMovementActive = false;

        stateManager.ChangeState(newState);
    }
    public void BeginAttack1Movement()
    {
        if (stateManager.CurrentState != attackState)
            return;

        isAnimationMovementActive = true;
    }

    public void EndAttack1Movement()
    {
        if (stateManager.CurrentState != attackState)
            return;

        isAnimationMovementActive = false;
        StopMovement();
    }
    public void BeginWalkMovement()
    {
        if (stateManager.CurrentState != walkState)
            return;

        isAnimationMovementActive = true;
    }

    public void EndWalkMovement()
    {
        if (stateManager.CurrentState != walkState)
            return;

        isAnimationMovementActive = false;
        StopMovement();
    }
    public void BeginWalkRepeatMovement()
    {
        if (stateManager.CurrentState != walkRepeatState)
            return;

        isAnimationMovementActive = true;
    }

    public void EndWalkRepeatMovement()
    {
        if (stateManager.CurrentState != walkRepeatState)
            return;

        isAnimationMovementActive = false;
        StopMovement();
    }
    public void BeginChaseMovement()
    {
        if (stateManager.CurrentState != chaseState)
            return;

        isAnimationMovementActive = true;
    }

    public void EndChaseMovement()
    {
        if (stateManager.CurrentState != chaseState)
            return;

        isAnimationMovementActive = false;
        StopMovement();
    }
    public void BeginChaseAgainMovement()
    {
        if (stateManager.CurrentState != chaseAgainState)
            return;

        isAnimationMovementActive = true;
    }

    public void EndChaseAgainMovement()
    {
        if (stateManager.CurrentState != chaseAgainState)
            return;

        isAnimationMovementActive = false;
        StopMovement();
    }
    public void MoveTowardsAttackPosition(Vector2 destination)
    {
        Vector2 direction = destination - rb.position;

        if (direction.sqrMagnitude <= 0.0025f)
        {
            StopMovement();
            return;
        }

        float distance = direction.magnitude;

        float speed = Mathf.Min(
            attack1JumpSpeed,
            distance / Time.fixedDeltaTime
        );

        direction.Normalize();

        rb.linearVelocity = direction * speed;
        SetFacingDirection(direction.x);
    }
    public void BeginAttack1Hitbox()
    {
        if (stateManager.CurrentState != attackState)
            return;

        slimeAttackHitbox?.EnableHitbox();
    }

    public void EndAttack1Hitbox()
    {
        slimeAttackHitbox?.DisableHitbox();
    }
    public void BeginAttack2Hitbox()
    {
        if (stateManager.CurrentState != attack2State)
            return;

        slimeAttack2Hitbox?.EnableHitbox();
    }
    public void EndAttack2Hitbox()
    {
        slimeAttack2Hitbox?.DisableHitbox();
    }
    public void DisableAllAttackHitboxes()
    {
        slimeAttackHitbox?.DisableHitbox();
        slimeAttack2Hitbox?.DisableHitbox();
    }
    public void StartAttack1Cooldown()
    {
        float randomCooldown = Random.Range(
            minAttack1Cooldown,
            maxAttack1Cooldown
        );

        nextAttack1Time = Time.time + randomCooldown;
    }
    private void SetFacingDirection(float directionX)
    {
        if (Mathf.Approximately(directionX, 0f))
            return;

        bool faceLeft = directionX < 0;

        // Lật Sprite.
        spriteRenderer.flipX = faceLeft;

        if (slimeAttack2Hitbox == null)
            return;

        Transform rootTransform = enemyRoot != null
            ? enemyRoot.transform
            : transform;

        Vector3 localPosition = attack2HitboxRootLocalPosition;

        localPosition.x = Mathf.Abs(attack2HitboxRootLocalPosition.x)
                         * (faceLeft ? -1f : 1f);

        slimeAttack2Hitbox.transform.position =
            rootTransform.TransformPoint(localPosition);
    }
    public void FaceTarget(CreatureIdentity target)
    {
        if (target == null)
            return;

        float directionX =
            target.transform.position.x - rb.position.x;

        SetFacingDirection(directionX);
    }
}
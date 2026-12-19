using UnityEngine;

public class EliteSlimeMovement : MonoBehaviour, IEnemyDeath, IEnemyKnockdown
{
    [Header("References")]
    [SerializeField] private StateManager stateManager;
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private EliteSlimeAnimationManager animationManager;
    [SerializeField] private EnemyTargeting enemyTargeting;
    [SerializeField] private GameObject enemyRoot;
    [SerializeField] private CreatureIdentity identity;
    [SerializeField] private EnemyHealthAndStability health;

    public CreatureIdentity Identity => identity;

    [Header("Knockdown Interaction")]
    [SerializeField] private EnemyKnockDownInteraction knockdownInteraction;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 0.6f;

    [Header("Chase")]
    [SerializeField] private float chaseSpeed = 1f;
    [SerializeField] private float attackRange = 0.8f;

    [Header("Attack 1")]
    [SerializeField] private float attack1JumpSpeed = 1.2f;
    [SerializeField] private float attack1CooldownMin = 6f;
    [SerializeField] private float attack1CooldownMax = 10f;
    [SerializeField] private CreatureAttackHitbox attack1Hitbox;

    [Header("Attack 2")]
    [SerializeField] private float attack2Range = 0.5f;
    [SerializeField] private float attack2CooldownMin = 1f;
    [SerializeField] private float attack2CooldownMax = 2f;
    [SerializeField] private CreatureAttackHitbox attack2Hitbox;

    [Header("Attack 3")]
    [SerializeField, Range(1f, 180f)]
    private float attack3ConeAngle = 30f;
    [SerializeField] private float attack3MinRange = 3f;
    [SerializeField] private float attack3Cooldown = 5f;
    [SerializeField] private bool isTargetInAttack3Cone;

    [Header("Low Health Attack Cooldowns (<50% HP)")]
    [SerializeField] private float lowHealthAttack1CooldownMin = 1f;
    [SerializeField] private float lowHealthAttack1CooldownMax = 2f;
    [SerializeField] private float lowHealthAttack2CooldownMin = 1f;
    [SerializeField] private float lowHealthAttack2CooldownMax = 1f;
    [SerializeField] private float lowHealthAttack3Cooldown = 0f;
    [SerializeField] private bool isBelowPercentHealth;

    [Header("Pack Return")]
    [SerializeField] private PackMember packMember;
    [SerializeField] private float returnSpeed = 1.2f;

    private float nextAttack1Time;
    private float nextAttack2Time;
    private float nextAttack3Time;

    public bool IsAttack1CooldownReady => Time.time >= nextAttack1Time;
    public bool IsAttack2CooldownReady => Time.time >= nextAttack2Time;
    public bool IsAttack3CooldownReady => Time.time >= nextAttack3Time;

    private EliteSlimeIdleState idleState;
    private EliteSlimeWalkState walkState;
    private EliteSlimeWalkRepeatState walkRepeatState;
    private EliteSlimeDeathState deathState;
    private EliteSlimeKnockdownState knockdownState;
    private EliteSlimeChaseState chaseState;
    private EliteSlimeChaseAgainState chaseAgainState;
    private EliteSlimeReadyToAttackState readyToAttackState;
    private EliteSlimeAttack1State attack1State;
    private EliteSlimeAttack2State attack2State;
    private EliteSlimeAttack3State attack3State;
    private EliteSlimeReturnState returnState;

    public bool IsAnimationFinished { get; private set; }
    public bool IsAnimationMovementActive { get; private set; }

    public GameObject EnemyRoot =>
        enemyRoot != null ? enemyRoot : gameObject;

    public CreatureIdentity CurrentTarget =>
        enemyTargeting != null ? enemyTargeting.CurrentTarget : null;

    public Vector2 OwnerPosition =>
        identity != null ? identity.OwnerPosition : (Vector2)transform.position;

    public bool NeedsToReturn =>
        packMember != null && packMember.NeedsToReturn;

    public bool IsIdle =>
        stateManager != null && stateManager.CurrentState == idleState;

    public bool IsWalking =>
        stateManager != null && stateManager.CurrentState == walkState;

    public bool IsWalkingRepeat =>
        stateManager != null && stateManager.CurrentState == walkRepeatState;

    public bool IsChasing =>
        stateManager != null && stateManager.CurrentState == chaseState;

    public bool IsChasingAgain =>
        stateManager != null && stateManager.CurrentState == chaseAgainState;

    public bool IsReadyToAttack =>
        stateManager != null && stateManager.CurrentState == readyToAttackState;

    public bool IsAttacking1 =>
        stateManager != null && stateManager.CurrentState == attack1State;

    public bool IsAttacking2 =>
        stateManager != null && stateManager.CurrentState == attack2State;

    public bool IsAttacking3 =>
        stateManager != null && stateManager.CurrentState == attack3State;

    public bool IsReturning =>
        stateManager != null && stateManager.CurrentState == returnState;

    private void Awake()
    {
        if (stateManager == null)
            stateManager = GetComponent<StateManager>();

        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (animationManager == null)
            animationManager = GetComponent<EliteSlimeAnimationManager>();

        if (enemyTargeting == null)
            enemyTargeting = GetComponentInParent<EnemyTargeting>();

        if (enemyRoot == null)
            enemyRoot = transform.root.gameObject;

        if (identity == null)
            identity = GetComponentInParent<CreatureIdentity>();

        if (health == null)
        {
            health = GetComponentInParent<EnemyHealthAndStability>();

            if (health == null && enemyRoot != null)
            {
                health = enemyRoot.GetComponentInChildren<EnemyHealthAndStability>(true);
            }
        }

        if (health == null)
        {
            Debug.LogWarning(
                $"{name}: EnemyHealthAndStability not found. " +
                "Low-health cooldown settings will not activate.",
                this
            );
        }

        if (packMember == null)
            packMember = GetComponentInParent<PackMember>();

        if (knockdownInteraction == null)
        {
            knockdownInteraction =
                GetComponentInChildren<EnemyKnockDownInteraction>(true);
        }

        idleState = new EliteSlimeIdleState(this);
        walkState = new EliteSlimeWalkState(this);
        walkRepeatState = new EliteSlimeWalkRepeatState(this);
        deathState = new EliteSlimeDeathState(this);
        knockdownState = new EliteSlimeKnockdownState(this);
        chaseState = new EliteSlimeChaseState(this);
        chaseAgainState = new EliteSlimeChaseAgainState(this);
        readyToAttackState = new EliteSlimeReadyToAttackState(this);
        attack1State = new EliteSlimeAttack1State(this);
        attack2State = new EliteSlimeAttack2State(this);
        attack3State = new EliteSlimeAttack3State(this);
        returnState = new EliteSlimeReturnState(this);
    }

    private void Start()
    {
        stateManager.ChangeState(idleState);

        if (packMember == null)
        {
            Debug.LogWarning(
                $"{name}: PackMember not found!",
                this
            );
        }
        else if (packMember.AssignedPack == null)
        {
            Debug.LogWarning(
                $"{name}: PackAnchor is not assigned to PackMember!",
                this
            );
        }
    }

    private void Update()
    {
        bool currentlyBelowHalfHealth = IsHealthBelowPercent();

        if (currentlyBelowHalfHealth && !isBelowPercentHealth)
        {
            nextAttack3Time = Time.time;
        }

        isBelowPercentHealth = currentlyBelowHalfHealth;

        IsTargetInAttack3Cone(CurrentTarget);
    }

    private bool IsHealthBelowPercent()
    {
        if (health == null || health.MaxHp <= 0)
            return false;

        return (float)health.CurrentHp / health.MaxHp < 0.35f;
    }

    // =========================
    // MOVEMENT
    // =========================

    public void Move(Vector2 direction)
    {
        if (rb == null)
            return;

        rb.linearVelocity = direction.normalized * moveSpeed;

        SetFacingDirection(direction.x);
    }

    public void Chase(CreatureIdentity target)
    {
        if (rb == null || target == null)
        {
            StopMovement();
            return;
        }

        Vector2 direction = target.TargetPosition - OwnerPosition;

        rb.linearVelocity = direction.normalized * chaseSpeed;

        SetFacingDirection(direction.x);
    }

    public void Chase(Vector2 direction)
    {
        if (rb == null || direction.sqrMagnitude <= 0.0001f)
        {
            StopMovement();
            return;
        }

        direction.Normalize();

        rb.linearVelocity = direction * chaseSpeed;

        SetFacingDirection(direction.x);
    }

    public void StopMovement()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    private void SetFacingDirection(float directionX)
    {
        if (Mathf.Approximately(directionX, 0f))
            return;

        if (spriteRenderer != null)
            spriteRenderer.flipX = directionX < 0;
    }

    // =========================
    // TARGET CHECK
    // =========================

    public bool IsTargetInAttackRange(CreatureIdentity target)
    {
        if (target == null)
            return false;

        float distance = Vector2.Distance(
            OwnerPosition,
            target.TargetPosition
        );

        return distance <= attackRange;
    }

    public bool IsTargetInAttack2Range(CreatureIdentity target)
    {
        if (target == null)
            return false;

        float distance = Vector2.Distance(
            OwnerPosition,
            target.TargetPosition
        );

        return distance <= attack2Range;
    }

    public bool IsTargetInAttack3Cone(CreatureIdentity target)
    {
        isTargetInAttack3Cone = false;

        if (target == null)
            return false;

        Vector2 directionToTarget =
            target.TargetPosition - OwnerPosition;

        float distance = directionToTarget.magnitude;

        // Target phải cách Elite Slime ít nhất 3 đơn vị.
        if (distance < attack3MinRange)
            return false;

        Vector2 forward = spriteRenderer != null && spriteRenderer.flipX
            ? Vector2.left
            : Vector2.right;

        // Target phải nằm phía trước.
        if (Vector2.Dot(forward, directionToTarget) <= 0f)
            return false;

        // Kiểm tra góc hình nón.
        float angle = Vector2.Angle(
            forward,
            directionToTarget
        );

        isTargetInAttack3Cone =
            angle <= attack3ConeAngle * 0.5f;

        return isTargetInAttack3Cone;
    }

    // =========================
    // ANIMATION
    // =========================

    public void SetAnimationFinished(bool finished)
    {
        IsAnimationFinished = finished;
    }

    // =========================
    // WALK MOVEMENT
    // =========================

    public void BeginWalkMovement()
    {
        if (!IsWalking && !IsWalkingRepeat)
            return;

        IsAnimationMovementActive = true;
    }

    public void EndWalkMovement()
    {
        if (!IsWalking && !IsWalkingRepeat)
            return;

        IsAnimationMovementActive = false;
        StopMovement();
    }

    // =========================
    // CHASE MOVEMENT
    // =========================

    public void BeginChaseMovement()
    {
        if (!IsChasing && !IsChasingAgain)
            return;

        IsAnimationMovementActive = true;
    }

    public void EndChaseMovement()
    {
        if (!IsChasing && !IsChasingAgain)
            return;

        IsAnimationMovementActive = false;
        StopMovement();
    }

    // =========================
    // RETURN MOVEMENT
    // =========================

    public void BeginReturnMovement()
    {
        if (!IsReturning)
            return;

        IsAnimationMovementActive = true;
    }

    public void EndReturnMovement()
    {
        if (!IsReturning)
            return;

        IsAnimationMovementActive = false;
        StopMovement();
    }

    public void MoveTowardsPackAnchor()
    {
        if (rb == null ||
            packMember == null ||
            packMember.AssignedPack == null)
        {
            StopMovement();
            return;
        }

        Vector2 destination =
            packMember.AssignedPack.transform.position;

        Vector2 direction = destination - OwnerPosition;

        float distance = direction.magnitude;

        if (distance <= 0.001f)
        {
            StopMovement();
            return;
        }

        float speed = Mathf.Min(
            returnSpeed,
            distance / Time.fixedDeltaTime
        );

        direction.Normalize();

        rb.linearVelocity = direction * speed;

        SetFacingDirection(direction.x);
    }

    // =========================
    // STATE TRANSITIONS
    // =========================

    private void ChangeState(IState newState)
    {
        if (stateManager == null || newState == null)
            return;

        if (stateManager.CurrentState == newState)
            return;

        IsAnimationMovementActive = false;

        stateManager.ChangeState(newState);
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

    public void ToChase()
    {
        ChangeState(chaseState);
    }

    public void ToChaseAgain()
    {
        ChangeState(chaseAgainState);
    }

    public void ToReadyToAttack()
    {
        ChangeState(readyToAttackState);
    }

    public void ToAttack1()
    {
        ChangeState(attack1State);
    }

    public void ToAttack2()
    {
        ChangeState(attack2State);
    }

    public void ToAttack3()
    {
        ChangeState(attack3State);
    }

    public void ToReturn()
    {
        ChangeState(returnState);
    }

    public void ToDeath()
    {
        ChangeState(deathState);
    }

    public void ToKnockdown()
    {
        ChangeState(knockdownState);
    }

    // =========================
    // DEATH & KNOCKDOWN
    // =========================

    public void PlayDeadAnimation()
    {
        animationManager.PlayDeadAnimation();
    }

    public void PlayKnockdownAnimation()
    {
        animationManager.PlayKnockdownAnimation();
    }

    public void Die()
    {
        ToDeath();
    }

    public void KnockDown()
    {
        ToKnockdown();
    }

    public void ShowKnockdownInteraction()
    {
        if (knockdownInteraction == null)
        {
            Debug.LogWarning(
                "Elite Slime Knockdown Interaction is not assigned."
            );

            return;
        }

        knockdownInteraction.Show();
    }

    // =========================
    // ATTACK 1
    // =========================

    public void StartAttack1Cooldown()
    {
        float cooldownMin = IsHealthBelowPercent()
            ? lowHealthAttack1CooldownMin
            : attack1CooldownMin;

        float cooldownMax = IsHealthBelowPercent()
            ? lowHealthAttack1CooldownMax
            : attack1CooldownMax;

        float randomCooldown = Random.Range(
            cooldownMin,
            cooldownMax
        );

        nextAttack1Time = Time.time + randomCooldown;

        Debug.Log(
            $"[{name}] Attack 1 cooldown: {randomCooldown:F2}s",
            this
        );
    }

    public void MoveInAttackDirection(Vector2 direction)
    {
        if (rb == null || direction.sqrMagnitude <= 0.0001f)
        {
            StopMovement();
            return;
        }

        direction.Normalize();

        rb.linearVelocity = direction * attack1JumpSpeed;

        SetFacingDirection(direction.x);
    }

    public void BeginAttack1Movement()
    {
        if (!IsAttacking1)
            return;

        IsAnimationMovementActive = true;
    }

    public void EndAttack1Movement()
    {
        if (!IsAttacking1)
            return;

        IsAnimationMovementActive = false;
        StopMovement();
    }

    public void BeginAttack1Hitbox()
    {
        if (!IsAttacking1)
            return;

        attack1Hitbox?.EnableHitbox();
    }

    public void DisableAttack1Hitbox()
    {
        attack1Hitbox?.DisableHitbox();
    }

    public void EndAttack1Hitbox()
    {
        attack1Hitbox?.DisableHitbox();
    }

    public void FaceTarget(CreatureIdentity target)
    {
        if (target == null)
            return;

        Vector2 direction = target.TargetPosition - OwnerPosition;

        SetFacingDirection(direction.x);
    }

    // =========================
    // ATTACK 2
    // =========================

    public void StartAttack2Cooldown()
    {
        float cooldownMin = IsHealthBelowPercent()
            ? lowHealthAttack2CooldownMin
            : attack2CooldownMin;

        float cooldownMax = IsHealthBelowPercent()
            ? lowHealthAttack2CooldownMax
            : attack2CooldownMax;

        float randomCooldown = Random.Range(
            cooldownMin,
            cooldownMax
        );

        nextAttack2Time = Time.time + randomCooldown;

        Debug.Log(
            $"[{name}] Attack 2 cooldown: {randomCooldown:F2}s",
            this
        );
    }

    public void BeginAttack2Hitbox()
    {
        if (!IsAttacking2)
            return;

        attack2Hitbox?.EnableHitbox();
    }

    public void EndAttack2Hitbox()
    {
        attack2Hitbox?.DisableHitbox();
    }

    // =========================
    // ATTACK 3
    // =========================

    public void StartAttack3Cooldown()
    {
        float cooldown = IsHealthBelowPercent()
            ? lowHealthAttack3Cooldown
            : attack3Cooldown;

        nextAttack3Time = Time.time + cooldown;

        Debug.Log(
            $"[{name}] Attack 3 cooldown: {cooldown:F2}s",
            this
        );
    }
    public void ResetAttack1Cooldown()
    {
        nextAttack1Time = 0f;
    }

    public void DisableAllAttackHitboxes()
    {
        attack1Hitbox?.DisableHitbox();
        attack2Hitbox?.DisableHitbox();
    }
}
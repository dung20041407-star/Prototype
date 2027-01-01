using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private TouchController touchController;
    [SerializeField] private StateManager stateManager;
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private RestPanelUI restPanelUI;
    [SerializeField] private LevelUpPanelUI levelUpPanelUI;
    [SerializeField] private EquipmentButtonUI equipmentButtonUI;
    [SerializeField] private AdvancedMaterialButtonUI advancedMaterialButtonUI;
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private BackpackInventory backpackInventory;
    [SerializeField] private Animator animator;

    private float movementThreshold = 15f;

    public RestPanelUI RestPanelUI => restPanelUI;
    public LevelUpPanelUI LevelUpPanelUI => levelUpPanelUI;
    public EquipmentButtonUI EquipmentButtonUI => equipmentButtonUI;
    public AdvancedMaterialButtonUI AdvancedMaterialButtonUI => advancedMaterialButtonUI;
    public EquipmentManager EquipmentManager => equipmentManager;
    public PlayerStats PlayerStats => playerStats;
    public DamageZone damageZone;

    private IdleState idleState;
    private PowerUpState powerUpState;
    public bool IsPoweringUp => powerUpState != null && stateManager.CurrentState == powerUpState;
    public bool CanPowerUp => idleState != null && stateManager.CurrentState == idleState
        && !IsMoving && animator && animator.isActiveAndEnabled && Time.timeScale > 0f;

    public bool TryPowerUp()
    {
        if (!CanPowerUp || !animator.HasState(0, PowerUpState.AnimationHash)) return false;
        powerUpState ??= new PowerUpState(this, animator, () => stateManager.ChangeState(idleState));
        stateManager.ChangeState(powerUpState);
        return IsPoweringUp;
    }
    private WalkState walkState;
    private RunState runState;
    private DashState dashState;
    private AttackState attackState;
    private AttackState2 attackState2;
    private AttackState3 attackState3;
    private AttackState4 attackState4;
    private AttackState5 attackState5;
    private RestState restState;
    private RestToIdleState restToIdleState;
    private HealState healState;
    private KnockbackState knockbackState;

    public DashState DashState => dashState;

    // Knockback is a protected state. Other states cannot interrupt it.
    public bool IsKnockbacking =>
        stateManager != null &&
        knockbackState != null &&
        stateManager.CurrentState == knockbackState;

    public bool IsKnockbackAnimationFinished =>
        knockbackState != null && knockbackState.IsAnimationFinished;

    public void ToIdle()
    {
        if (IsPoweringUp || (IsKnockbacking && !IsKnockbackAnimationFinished))
            return;

        stateManager.ChangeState(idleState);
    }

    public void ToWalk()
    {
        if (IsPoweringUp || IsKnockbacking) return;
        stateManager.ChangeState(walkState);
    }

    public void ToRun()
    {
        if (IsPoweringUp || IsKnockbacking) return;
        stateManager.ChangeState(runState);
    }

    public void ToRest()
    {
        if (IsPoweringUp || IsKnockbacking) return;
        stateManager.ChangeState(restState);
    }

    public void ToRestToIdle()
    {
        if (IsPoweringUp || IsKnockbacking) return;
        stateManager.ChangeState(restToIdleState);
    }

    public void ToDash()
    {
        if (IsPoweringUp || IsKnockbacking) return;
        stateManager.ChangeState(dashState);
    }

    public void ToHeal()
    {
        if (IsPoweringUp || IsKnockbacking) return;
        stateManager.ChangeState(healState);
    }

    public void ToAttack()
    {
        if (IsPoweringUp || IsKnockbacking) return;
        stateManager.ChangeState(attackState);
    }

    public void ToAttack2()
    {
        if (IsPoweringUp || IsKnockbacking) return;
        stateManager.ChangeState(attackState2);
    }

    public void ToAttack3()
    {
        if (IsPoweringUp || IsKnockbacking) return;
        stateManager.ChangeState(attackState3);
    }

    public void ToAttack4()
    {
        if (IsPoweringUp || IsKnockbacking) return;
        stateManager.ChangeState(attackState4);
    }

    public void ToAttack5()
    {
        if (IsPoweringUp || IsKnockbacking) return;
        stateManager.ChangeState(attackState5);
    }

    [SerializeField] private bool isMoving;
    public bool IsMoving => isMoving;

    [SerializeField] private bool isMovingFast;
    public bool IsMovingFast => isMovingFast;

    [SerializeField] private float number = 30f;
    [SerializeField] private float speed = 1f;
    [SerializeField] private float vectorMagnitudeClamp = 200f;

    [Header("Facing")]
    [SerializeField] private bool isFacingRight = true;

    [Header("Attack")]
    public bool IsAttacking1 => stateManager.CurrentState == attackState;
    public bool IsAttacking2 => stateManager.CurrentState == attackState2;
    public bool IsAttacking3 => stateManager.CurrentState == attackState3;
    public bool IsAttacking4 => stateManager.CurrentState == attackState4;
    public bool IsAttacking5 => stateManager.CurrentState == attackState5;

    public bool IsAttacking =>
        IsAttacking1 || IsAttacking5 || IsAttacking2 || IsAttacking3 || IsAttacking4;

    public bool IsDashing => stateManager.CurrentState == dashState;
    public bool IsResting => stateManager.CurrentState == restState;
    public bool IsRestToIdle => stateManager.CurrentState == restToIdleState;
    public bool IsHealing => stateManager.CurrentState == healState;

    public bool IsHealAnimationFinished { get; private set; }
    public bool HealRequested { get; private set; }
    public bool IsHealApplied { get; private set; }
    public bool IsRestToIdleAnimationFinished { get; private set; }
    public bool IsFacingRight => isFacingRight;
    public bool IsAttackAnimationFinished { get; private set; }
    public bool IsAttackPhaseFinished { get; private set; }
    public Vector2 DashDirection => dashState.Direction;
    public bool DashRequested { get; private set; }
    public float CurrentDamageScale { get; private set; } = 1f;

    private Rigidbody2D rb;

    private const string ManualAttackKey = "Player.ManualAttack";
    public bool ManualAttack { get; private set; }
    private bool attackQueued;

    public void ToggleAttackMode()
    {
        ManualAttack = !ManualAttack;
        attackQueued = false;
        PlayerPrefs.SetInt(ManualAttackKey, ManualAttack ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void RequestAttack()
    {
        if (ManualAttack && isActiveAndEnabled && Time.timeScale > 0f &&
            (stateManager.CurrentState == idleState || IsAttacking))
            attackQueued = true;
    }

    public bool WantsAttack => ManualAttack ? attackQueued : damageZone.HasEnemy;

    public void ClearAttackRequest() => attackQueued = false;

    private void OnDisable() => ClearAttackRequest();

    private void Awake()
    {
        ManualAttack = PlayerPrefs.GetInt(ManualAttackKey, 0) == 1;
        rb = GetComponent<Rigidbody2D>();

        if (stateManager == null)
            stateManager = GetComponent<StateManager>();

        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        idleState = new IdleState(this);
        walkState = new WalkState(this);
        runState = new RunState(this);
        restState = new RestState(this);
        restToIdleState = new RestToIdleState(this);
        dashState = new DashState(this);
        healState = new HealState(this);
        attackState = new AttackState(this);
        attackState5 = new AttackState5(this);
        attackState4 = new AttackState4(this);
        attackState3 = new AttackState3(this);
        attackState2 = new AttackState2(this);
        knockbackState = new KnockbackState(this);

        stateManager.ChangeState(idleState);
    }

    private void Update()
    {
        if (IsPoweringUp || IsKnockbacking)
        {
            isMoving = false;
            isMovingFast = false;
            UpdateAnimationSpeed();
            return;
        }

        UpdateMovementState();
        UpdateFacingDirection();
        FlipPlayer();
        UpdateRestState();
        UpdateAnimationSpeed();
    }

    public void StartKnockback(Vector2 direction, float knockbackSpeed)
    {
        if (IsPoweringUp || IsKnockbacking || direction.sqrMagnitude <= 0.0001f)
            return;

        if (knockbackState == null || stateManager == null)
            return;

        knockbackState.Prepare(direction, knockbackSpeed);

        // Prevent pending player actions from executing immediately after knockback.
        DashRequested = false;
        HealRequested = false;

        stateManager.ChangeState(knockbackState);
    }

    public void SetKnockbackAnimationFinished(bool value)
    {
        if (knockbackState != null)
            knockbackState.SetAnimationFinished(value);
    }

    public void StopKnockbackMovement()
    {
        if (!IsKnockbacking || knockbackState == null)
            return;

        knockbackState.StopKnockbackMovement();
    }

    public void ApplyKnockbackVelocity(Vector2 direction, float knockbackSpeed)
    {
        if (rb == null)
            return;

        rb.linearVelocity = direction.normalized * knockbackSpeed;
    }

    public void RequestDash()
    {
        if (IsPoweringUp || IsKnockbacking)
            return;

        DashRequested = true;
    }

    public void ClearDashRequest()
    {
        DashRequested = false;
    }

    private void UpdateFacingDirection()
    {
        if (IsAttacking || IsResting || IsRestToIdle || IsHealing || IsKnockbacking)
            return;

        Vector2 movementVector;

        if (IsDashing)
            movementVector = DashDirection;
        else
            movementVector = CalculateMovementVector();

        if (movementVector.x > 0f)
            isFacingRight = true;
        else if (movementVector.x < 0f)
            isFacingRight = false;
    }

    public Vector2 CalculateMovementVector()
    {
        if (touchController == null || !touchController.IsMoving)
            return Vector2.zero;

        return (touchController.CurrentTouchPosition - touchController.MovementStartPosition).normalized;
    }

    public float CalculateMovementSpeed()
    {
        if (touchController == null || !touchController.IsMoving)
            return 0f;

        float vectorMagnitude =
            (touchController.CurrentTouchPosition - touchController.MovementStartPosition).magnitude;

        if (vectorMagnitude < movementThreshold)
            return 0f;

        if (vectorMagnitude > vectorMagnitudeClamp)
            vectorMagnitude = vectorMagnitudeClamp;

        return vectorMagnitude;
    }

    private float CalculateNormalizedMovementSpeed()
    {
        float magnitude = CalculateMovementSpeed();

        return Mathf.InverseLerp(
            0f,
            vectorMagnitudeClamp,
            magnitude
        ) * 100f;
    }

    public void Move(float movementSpeed)
    {
        if (IsPoweringUp || IsKnockbacking)
            return;

        if (IsAttacking)
        {
            StopMovement();
            return;
        }

        MoveInDirection(CalculateMovementVector(), movementSpeed);
    }

    public void MoveInDirection(Vector2 direction, float movementSpeed)
    {
        if (IsPoweringUp || IsKnockbacking)
            return;

        if (IsAttacking)
        {
            StopMovement();
            return;
        }

        if (rb == null || playerStats == null)
            return;

        rb.linearVelocity = direction * movementSpeed * (speed / 60f) * playerStats.MoveSpeed;
    }

    public void StopMovement()
    {
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    private void FlipPlayer()
    {
        if (IsResting || IsRestToIdle || IsHealing || IsKnockbacking)
            return;

        float direction = isFacingRight ? 1f : -1f;
        transform.localScale = new Vector3(direction, 1f, 1f);
    }
    public void FaceKnockbackSource(Vector2 knockbackDirection)
    {
        float facingDirectionX = -knockbackDirection.x;

        if (facingDirectionX > 0.0001f)
            isFacingRight = true;
        else if (facingDirectionX < -0.0001f)
            isFacingRight = false;

        float scaleDirection = isFacingRight ? 1f : -1f;
        transform.localScale = new Vector3(scaleDirection, 1f, 1f);
    }
    private void UpdateMovementState()
    {
        if (IsHealing || IsKnockbacking)
        {
            isMoving = false;
            isMovingFast = false;
            return;
        }

        isMoving = CalculateMovementSpeed() > 0f;
        isMovingFast = CalculateNormalizedMovementSpeed() >= number;
    }

    public void SetAttackAnimationFinished(bool value)
    {
        IsAttackAnimationFinished = value;
    }

    public void SetAttackPhaseFinished(bool value)
    {
        IsAttackPhaseFinished = value;
    }

    public void SetDamageScale(float scale)
    {
        CurrentDamageScale = scale;
    }

    public void ResetDamageScale()
    {
        CurrentDamageScale = 1f;
    }

    public void SetRestToIdleAnimationFinished(bool value)
    {
        IsRestToIdleAnimationFinished = value;
    }

    private void UpdateRestState()
    {
        if (IsPoweringUp || IsKnockbacking)
            return;

        bool shouldRest =
            restPanelUI.IsPanelOpen ||
            levelUpPanelUI.IsPanelOpen ||
            equipmentButtonUI.IsPanelOpen ||
            advancedMaterialButtonUI.IsPanelOpen ||
            restPanelUI.IsCreatureInventoryOpen;

        if (shouldRest && !IsResting)
            ToRest();
        else if (!shouldRest && IsResting)
            ToRestToIdle();
    }

    private void UpdateAnimationSpeed()
    {
        if (animator == null)
            return;

        if (stateManager.CurrentState == runState)
        {
            animator.speed = playerStats.MoveSpeed;
        }
        else if (stateManager.CurrentState == attackState
            || stateManager.CurrentState == attackState2
            || stateManager.CurrentState == attackState3
            || stateManager.CurrentState == attackState4
            || stateManager.CurrentState == attackState5)
        {
            animator.speed = playerStats.AttackSpeed;
        }
        else
        {
            animator.speed = 1f;
        }
    }

    public void SetHealAnimationFinished(bool value)
    {
        IsHealAnimationFinished = value;
    }

    private bool requestedMPPotion;
    private bool usingMPPotion;

    public void RequestHeal() => RequestPotion(false);
    public void RequestMPPotion() => RequestPotion(true);

    private bool CanUsePotion(bool mp)
    {
        bool needsRecovery = mp ? playerStats.CanRestoreMP : playerStats.CurrentHp < playerStats.MaxHp;
        return needsRecovery && backpackInventory.HasPotion(mp);
    }

    private void RequestPotion(bool mp)
    {
        if (IsPoweringUp || IsKnockbacking || IsHealing) return;
        if (!CanUsePotion(mp)) return;
        requestedMPPotion = mp;
        HealRequested = true;
    }

    public void ClearHealRequest()
    {
        HealRequested = false;
    }

    public void SetHealApplied(bool value)
    {
        IsHealApplied = value;
    }

    public void ApplyHeal()
    {
        if (IsPoweringUp || IsKnockbacking || IsHealApplied)
            return;

        if (!CanUsePotion(usingMPPotion)) return;
        if (!backpackInventory.UsePotion(usingMPPotion)) return;

        if (usingMPPotion) playerStats.RestoreMPOverTime();
        else playerStats.Heal();
        SetHealApplied(true);
    }

    public bool CanHeal()
    {
        return CanUsePotion(requestedMPPotion);
    }

    public void Heal()
    {
        if (IsPoweringUp || IsKnockbacking || !HealRequested)
            return;

        ClearHealRequest();

        if (!CanHeal())
            return;

        usingMPPotion = requestedMPPotion;
        ToHeal();
    }
}

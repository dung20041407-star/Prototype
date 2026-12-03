using UnityEngine;
using UnityEngine.InputSystem;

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

    public DashState DashState => dashState;

    public void ToIdle() => stateManager.ChangeState(idleState);
    public void ToWalk() => stateManager.ChangeState(walkState);
    public void ToRun() => stateManager.ChangeState(runState);
    public void ToRest() => stateManager.ChangeState(restState);
    public void ToRestToIdle() => stateManager.ChangeState(restToIdleState);
    public void ToDash() => stateManager.ChangeState(dashState);

    public void ToHeal() => stateManager.ChangeState(healState);
    public void ToAttack() => stateManager.ChangeState(attackState);
    public void ToAttack2() => stateManager.ChangeState(attackState2);
    public void ToAttack3() => stateManager.ChangeState(attackState3);
    public void ToAttack4() => stateManager.ChangeState(attackState4);
    public void ToAttack5() => stateManager.ChangeState(attackState5);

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

    public bool IsAttacking => IsAttacking1 || IsAttacking5 || IsAttacking2 || IsAttacking3 || IsAttacking4;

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

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (stateManager == null)
            stateManager = GetComponent<StateManager>();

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

        stateManager.ChangeState(idleState);
    }

    private void Update()
    {
        UpdateMovementState();
        UpdateFacingDirection();
        FlipPlayer();
        UpdateRestState();
        UpdateAnimationSpeed();
    }

    public void RequestDash()
    {
        DashRequested = true;
    }

    public void ClearDashRequest()
    {
        DashRequested = false;
    }

    private void UpdateFacingDirection()
    {
        if (IsAttacking || IsResting || IsRestToIdle || IsHealing)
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
        if (!touchController.IsMoving)
            return Vector2.zero;

        return (touchController.CurrentTouchPosition - touchController.MovementStartPosition).normalized;
    }

    public float CalculateMovementSpeed()
    {
        if (!touchController.IsMoving)
            return 0f;

        float vectorMagnitude = (touchController.CurrentTouchPosition - touchController.MovementStartPosition).magnitude;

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
        if (IsAttacking)
        {
            StopMovement();
            return;
        }

        MoveInDirection(CalculateMovementVector(), movementSpeed);
    }

    public void MoveInDirection(Vector2 direction, float movementSpeed)
    {
        if (IsAttacking)
        {
            StopMovement();
            return;
        }

        rb.linearVelocity = direction * movementSpeed * (speed / 60f) * playerStats.MoveSpeed;
    }
    public void StopMovement()
    {
        rb.linearVelocity = Vector2.zero;
    }
    private void FlipPlayer()
    {
        if (IsResting || IsRestToIdle || IsHealing)
            return;
        float direction = isFacingRight ? 1f : -1f;

        transform.localScale = new Vector3(direction, 1f, 1f);
    }

    private void UpdateMovementState()
    {
        if (IsHealing)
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
        bool shouldRest = restPanelUI.IsPanelOpen || levelUpPanelUI.IsPanelOpen || equipmentButtonUI.IsPanelOpen || advancedMaterialButtonUI.IsPanelOpen;

        if (shouldRest && !IsResting)
            ToRest();
        else if (!shouldRest && IsResting)
            ToRestToIdle();
    }
    private void UpdateAnimationSpeed()
    {
        if (stateManager.CurrentState == runState)
        {
            animator.speed = playerStats.MoveSpeed;
        }else if (stateManager.CurrentState == attackState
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
    public void RequestHeal()
    {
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
        if (IsHealApplied)
            return;

        if (!backpackInventory.UsePotion())
            return;

        playerStats.Heal();
        SetHealApplied(true);
    }
    public bool CanHeal()
    {
        return backpackInventory.HasPotion();
    }
    public void Heal()
    {
        if (!HealRequested)
            return;

        ClearHealRequest();

        if (!CanHeal())
            return;

        ToHeal();
    }
}
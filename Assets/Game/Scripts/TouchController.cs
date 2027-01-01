using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

[DefaultExecutionOrder(-100)]
public class TouchController : MonoBehaviour
{
    [SerializeField] private Movement movement;

    [SerializeField] private WorldInteractionInput worldInteractionInput;

    [SerializeField, Min(0.01f)] private float tapDuration = 0.2f;
    [SerializeField, Min(1f)] private float tapSlop = 15f;
    private double pressedAt;
    private int movementTouchId = -1;

    [SerializeField] private bool isMoving;
    public bool IsMoving => isMoving;

    private Vector2 movementStartPosition;
    private Vector2 currentMovementPosition;

    public Vector2 MovementStartPosition => movementStartPosition;
    public Vector2 CurrentTouchPosition => currentMovementPosition;

    private void Update()
    {
        ReadTouches();

        if (movementTouchId != -1 && !IsMovementTouchStillPressed())
        {
            EndMovementSession();
        }

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            if (isMoving)
            {
                TriggerDash();
            }
        }
    }

    private void ReadTouches()
    {
        if (Touchscreen.current == null)
            return;

        var touches = Touchscreen.current.touches;

        for (int i = 0; i < touches.Count; i++)
        {
            TouchControl touch = touches[i];

            if (touch.press.wasPressedThisFrame)
            {
                HandleTouchBegan(touch);
            }

            if (touch.press.isPressed)
            {
                HandleTouchHeld(touch);
            }

            if (touch.press.wasReleasedThisFrame)
            {
                HandleTouchReleased(touch);
            }
        }
    }

    private void HandleTouchBegan(TouchControl touch)
    {
        int touchId = touch.touchId.ReadValue();
        Vector2 position = touch.position.ReadValue();

        if (movementTouchId == -1)
        {
            if (IsTouchBlocked(position))
                return;

            if (worldInteractionInput.TryInteract(position))
                return;

            movementTouchId = touchId;

            movementStartPosition = position;
            currentMovementPosition = position;

            pressedAt = Time.unscaledTimeAsDouble;
            isMoving = !movement.ManualAttack;

            return;
        }

        if (touchId != movementTouchId && isMoving && !IsTouchBlocked(position))
        {
            TriggerDash();
        }
    }

    private void HandleTouchHeld(TouchControl touch)
    {
        int touchId = touch.touchId.ReadValue();

        if (touchId != movementTouchId)
            return;

        currentMovementPosition = touch.position.ReadValue();
        if (!isMoving && !IsQuickTap(currentMovementPosition))
            isMoving = true;
    }

    private void HandleTouchReleased(TouchControl touch)
    {
        int touchId = touch.touchId.ReadValue();

        if (touchId != movementTouchId)
            return;

        Vector2 position = touch.position.ReadValue();
        if (!isMoving && touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Ended &&
            IsQuickTap(position) && !IsTouchBlocked(position))
            movement.RequestAttack();

        EndMovementSession();
    }

    private bool IsQuickTap(Vector2 position) =>
        Time.unscaledTimeAsDouble - pressedAt < tapDuration &&
        (position - movementStartPosition).sqrMagnitude < tapSlop * tapSlop;

    private void OnDisable() => EndMovementSession();

    private void EndMovementSession()
    {
        movementTouchId = -1;

        isMoving = false;

        movementStartPosition = Vector2.zero;
        currentMovementPosition = Vector2.zero;
    }

    private void TriggerDash()
    {
        if (movement.IsMoving && movement.IsMovingFast)
            movement.RequestDash();
    }

    private bool IsTouchBlocked(Vector2 position)
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointerData =
            new PointerEventData(EventSystem.current);

        pointerData.position = position;

        List<RaycastResult> results = new List<RaycastResult>();

        EventSystem.current.RaycastAll(pointerData, results);

        foreach (RaycastResult result in results)
        {
            if (result.gameObject.GetComponentInParent<InputBlocker>() != null ||
                result.gameObject.GetComponentInParent<UnityEngine.UI.Selectable>() != null)
                return true;
        }

        return false;
    }

    private bool IsMovementTouchStillPressed()
    {
        if (Touchscreen.current == null)
            return false;

        var touches = Touchscreen.current.touches;

        for (int i = 0; i < touches.Count; i++)
        {
            TouchControl touch = touches[i];

            if (touch.touchId.ReadValue() == movementTouchId)
            {
                return touch.press.isPressed;
            }
        }

        return false;
    }
}
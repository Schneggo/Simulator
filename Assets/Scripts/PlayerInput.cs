using System;
using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    public event EventHandler<EventArgs> OnInteractPerformed;
    
    private PlayerInputActions inputActions;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        EnablePlayer();
        SubscribeToEvents();
    }
    
    public void EnablePlayer()
    {
        inputActions.Player.Enable();
    }

    public Vector2 GetMovementVectorNormalized()
    {
        return inputActions.Player.Movement.ReadValue<Vector2>().normalized;
    }

    public Vector2 GetMouseDeltaVector()
    {
        return inputActions.Player.Mouse.ReadValue<Vector2>();
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void SubscribeToEvents()
    {
        inputActions.Player.Interact.performed += Interact_performed; ;
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteractPerformed?.Invoke(this, EventArgs.Empty);
    }
}

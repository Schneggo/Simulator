using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerInput : MonoBehaviour
{
    public event EventHandler<EventArgs> OnInteractPerformed;
    public event EventHandler<EventArgs> OnInteractHold;
    public event EventHandler<EventArgs> OnInteractStarted;
    public event EventHandler<EventArgs> OnInteractCanceled;
    public event EventHandler<EventArgs> OnInventoryPerformed;
    public event EventHandler<EventArgs> OnReloadPerformed;
    public event EventHandler<EventArgs> OnShootPerformed;
    public event EventHandler<EventArgs> OnWeaponSlot1Performed;
    public event EventHandler<EventArgs> OnWeaponSlot2Performed;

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
        inputActions.Player.Interact.performed += Interact_performed;
        inputActions.Player.Interact.started += Interact_Started;
        inputActions.Player.Interact.canceled += Interact_Canceled;
        inputActions.Player.Inventory.performed += Inventory_performed;
        inputActions.Player.Shoot.performed += Shoot_performed;
        inputActions.Player.Reload.performed += Reload_performed;
        inputActions.Player.WeaponSlot1.performed += WeaponSlot1_performed;
        inputActions.Player.WeaponSlot2.performed += WeaponSlot2_performed;
    }

    private void Interact_Canceled(InputAction.CallbackContext context)
    {
        OnInteractCanceled?.Invoke(this, EventArgs.Empty);
    }

    private void Interact_Started(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteractStarted?.Invoke(this, EventArgs.Empty);
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        if(obj.interaction is HoldInteraction)
        {
            OnInteractHold?.Invoke(this, EventArgs.Empty);
            Debug.Log("Hold interaction performed");
        }
        else
        {
            OnInteractPerformed?.Invoke(this, EventArgs.Empty);
            Debug.Log("Tap interaction performed");
        }

    }

    private void Inventory_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInventoryPerformed?.Invoke(this, EventArgs.Empty);
    }

    public void EnableCamera()
    {
        inputActions.Player.Mouse.Enable();
    }

    public void DisableCamera()
    {
        inputActions.Player.Mouse.Disable();
    }

    public void Reload_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnReloadPerformed?.Invoke(this, EventArgs.Empty);
    }

    public void Shoot_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnShootPerformed?.Invoke(this, EventArgs.Empty);
    }

    public void WeaponSlot1_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnWeaponSlot1Performed?.Invoke(this, EventArgs.Empty);
    }

    public void WeaponSlot2_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnWeaponSlot2Performed?.Invoke(this, EventArgs.Empty);
    }
}

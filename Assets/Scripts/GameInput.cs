using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class GameInput : MonoBehaviour
{
    public event EventHandler OnBoxInteractAction;
    public event EventHandler OnBallInteractAction;
    public event EventHandler OnBallDropAction;
    private PlayerInputActions playerInputActions;
    public static GameInput Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
        
        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();

        playerInputActions.Player.MoveBall.performed += MoveBall_performed;
        playerInputActions.Player.MoveBox.performed += MoveBox_performed;
        playerInputActions.Player.DropBall.performed += DropBall_performed;
    }
    private void OnDestroy()
    {
        playerInputActions.Player.Disable();

        playerInputActions.Player.MoveBall.performed -= MoveBall_performed;
        playerInputActions.Player.MoveBox.performed -= MoveBox_performed;
        playerInputActions.Player.DropBall.performed -= DropBall_performed;
    }
    private void DropBall_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnBallDropAction?.Invoke(this, EventArgs.Empty);
    }
    private void MoveBox_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnBoxInteractAction?.Invoke(this, EventArgs.Empty);
    }
    private void MoveBall_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnBallInteractAction?.Invoke(this, EventArgs.Empty);
    }
    public Vector2 GetBallMovementVectorNormalized()
    {
        Vector2 inputVector = playerInputActions.Player.MoveBall.ReadValue<Vector2>();
        inputVector = inputVector.normalized;
        return inputVector;
    }
    public Vector2 GetBoxMovementVectorNormalized()
    {
        Vector2 inputVector = playerInputActions.Player.MoveBox.ReadValue<Vector2>();
        inputVector = inputVector.normalized;
        return inputVector;
    }
}

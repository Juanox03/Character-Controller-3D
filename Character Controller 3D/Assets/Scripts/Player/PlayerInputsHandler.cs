using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputsHandler : MonoBehaviour
{
    public Vector2 MoveDir { get; private set; }
    public Vector2 LookDir { get; private set; }
    public bool IsRunning { get; private set;  }
    public bool IsJumping { get; private set; }

    PlayerInputs _inputs;

    private void OnEnable()
    {
        _inputs = new();

        _inputs.Player.Enable();

        _inputs.Player.Sprint.performed += ToggleSprint;

        _inputs.Player.Jump.performed += ToggleJumpTrue;
        _inputs.Player.Jump.canceled += ToggleJumpFalse;
    }

    private void OnDisable()
    {
        _inputs.Player.Sprint.performed -= ToggleSprint;

        _inputs.Player.Jump.performed -= ToggleJumpTrue;
        _inputs.Player.Jump.canceled -= ToggleJumpFalse;

        _inputs.Player.Disable();

        _inputs = null;
    }

    private void Update()
    {
        MoveDir = _inputs.Player.Move.ReadValue<Vector2>();
        LookDir = _inputs.Player.Look.ReadValue<Vector2>();

        if (MoveDir.sqrMagnitude < 0.01f)
            IsRunning = false;
    }

    private void ToggleSprint(InputAction.CallbackContext ctx)
    {
        IsRunning = !IsRunning;
    }

    private void ToggleJumpTrue(InputAction.CallbackContext ctx)
    {
        IsJumping = true;
    }

    private void ToggleJumpFalse(InputAction.CallbackContext ctx)
    {
        IsJumping = false;
    }
}
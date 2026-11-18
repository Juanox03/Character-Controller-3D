using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("----- REFERENCES -----")]
    [Header("--- SCRIPTS ---")]
    [SerializeField] PlayerInputsHandler _inputsHandler;
    [SerializeField] PlayerMovement _movement;
    [SerializeField] PlayerAnims _anims;
    [SerializeField] PlayerJump _jump;

    bool _canJump = true;

    private void Start()
    {
        GameManager.Instance.ToggleMouse(false);
    }

    private void Update()
    {
        Vector2 move = _jump.IsLanding ? Vector2.zero : _inputsHandler.MoveDir;

        _movement.SetMoveInput(_inputsHandler.MoveDir);
        _movement.SetLookInput(_inputsHandler.LookDir);
        _movement.ToggleSprint(_inputsHandler.IsRunning);
        _anims.SetMoveInput (_inputsHandler.MoveDir, _inputsHandler.IsRunning);

        if (_canJump)
        {
            if (_inputsHandler.IsJumping)
            {
                _canJump = false;

                _jump.RequestJump();
            }
        }

        if (!_inputsHandler.IsJumping)
            _canJump = true;
    }
}
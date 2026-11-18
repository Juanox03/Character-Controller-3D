using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Rigidbody _rigidbody;
    [SerializeField] Transform _orientation;
    [SerializeField] Transform _body;
    [SerializeField] Transform _cinemachineCameraTarget;
    [SerializeField] Transform _cameraPosition;

    [SerializeField] float _walkSpeed;
    [SerializeField] float _runSpeed;
    [SerializeField] float _rotationSpeed;
    [SerializeField] float _topClamp = 70;
    [SerializeField] float _bottomClamp = -30;
    [SerializeField] float _normalSensitivityX;
    [SerializeField] float _normalSensitivityY;
    float _currentSpeed;

    bool _isRunning;

    float _cinemachineTargetYaw;
    float _cinemachineTargetPitch;
    float _sensitivityY;
    float _sensitivityX;

    Vector2 _moveInput;
    Vector2 _lookInput;
    Vector3 _moveDir;

    [SerializeField] float _airAcceleration = 15f;

    private void Start()
    {
        SetSensitivity(_normalSensitivityX, _normalSensitivityY);
    }

    private void Update()
    {
        if (_moveDir.sqrMagnitude > 0.01f)
        {
            var targetRot = Quaternion.LookRotation(_moveDir);
            _body.rotation = Quaternion.RotateTowards(_body.rotation, targetRot, _rotationSpeed * Time.deltaTime);
        }
    }

    private void FixedUpdate()
    {
        _moveDir = _orientation.forward * _moveInput.y + _orientation.right * _moveInput.x;
        _moveDir.y = 0;
        _moveDir.Normalize();

        Movement();
    }


    private void LateUpdate()
    {
        Rotate();
    }

    void Movement()
    {
        _currentSpeed = _isRunning ? _runSpeed : _walkSpeed;

        var vel = _moveDir * _currentSpeed;
        vel.y = _rigidbody.linearVelocity.y;

        _rigidbody.linearVelocity = vel;
    }

    void Rotate()
    {
        _cinemachineTargetYaw += _lookInput.x * _sensitivityX;

        _cinemachineTargetPitch += _lookInput.y * _sensitivityY;

        _cinemachineTargetYaw = Mathf.Repeat(_cinemachineTargetYaw, 360);
        _cinemachineTargetPitch = Mathf.Clamp(_cinemachineTargetPitch, _bottomClamp, _topClamp);

        _cinemachineCameraTarget.rotation = Quaternion.Euler(_cinemachineTargetPitch, _cinemachineTargetYaw, 0.0f);

        Vector3 viewDir = transform.position - new Vector3(_cameraPosition.position.x, transform.position.y, _cameraPosition.position.z);

        if (viewDir.sqrMagnitude > 0.0001f)
            _orientation.forward = viewDir.normalized;
    }

    private void SetSensitivity(float newSensitivityX, float newSensitivityY)
    {
        _sensitivityX = newSensitivityX;
        _sensitivityY = newSensitivityY;
    }

    public void SetMoveInput(Vector2 input)
    {
        _moveInput = input;
    }

    public void SetLookInput(Vector2 input)
    {
        _lookInput = input;
    }

    public void ToggleSprint(bool value)
    {
        _isRunning = value;
    }
}
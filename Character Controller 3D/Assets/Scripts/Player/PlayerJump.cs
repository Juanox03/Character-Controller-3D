using UnityEngine;

public class PlayerJump : MonoBehaviour
{
    [Header("--- REFERENCES ---")]
    [SerializeField] Rigidbody _rigidbody;
    [SerializeField] Animator _animator;

    [Header("--- GROUND CHECK ---")]
    [SerializeField] Transform _groundCheck;
    [SerializeField] float _groundRadius = 0.25f;
    [SerializeField] LayerMask _groundMask;

    [Header("--- JUMP ---")]
    [SerializeField] float _jumpHeight = 1.5f;
    [SerializeField] float _gravityMultiplier = 2f;
    [SerializeField] float _coyoteTime = 0.1f;
    [SerializeField] float _jumpBufferTime = 0.1f;
    [SerializeField] float _jumpLockTime = 0.15f;

    [Header("--- ANIMATION ---")]
    [SerializeField] float _minAirTimeForLanding = 0.2f;
    [SerializeField] float _landLockTime = 0.4f;
    float _landCounter;

    public bool IsLanding => _landCounter > 0f;

    static readonly int JumpHash = Animator.StringToHash("Jump");
    static readonly int LandHash = Animator.StringToHash("Land");
    static readonly int GroundedHash = Animator.StringToHash("IsGrounded");

    public bool IsGrounded { get; private set; }

    bool _wasGrounded;
    float _coyoteCounter;
    float _bufferCounter;
    float _lockCounter;
    float _airTime;

    public void RequestJump()
    {
        _bufferCounter = _jumpBufferTime;
    }

    private void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        _lockCounter -= dt;
        _bufferCounter -= dt;
        _landCounter -= dt;

        if (IsLanding)
        {
            var v = _rigidbody.linearVelocity;
            _rigidbody.linearVelocity = new Vector3(0f, v.y, 0f);
        }

        bool hit = Physics.CheckSphere(_groundCheck.position, _groundRadius, _groundMask, QueryTriggerInteraction.Ignore);
        IsGrounded = hit && _lockCounter <= 0f;

        if (IsGrounded)
            _coyoteCounter = _coyoteTime;
        else
            _coyoteCounter -= dt;

        if (IsGrounded && !_wasGrounded)
            OnLand();
        else if (!IsGrounded)
            _airTime += dt;

        if (_bufferCounter > 0f && _coyoteCounter > 0f && !IsLanding)
            DoJump();

        if (!IsGrounded)
            _rigidbody.AddForce(Physics.gravity * (_gravityMultiplier - 1f), ForceMode.Acceleration);

        _wasGrounded = IsGrounded;

        _animator.SetBool(GroundedHash, IsGrounded);
    }

    void DoJump()
    {
        float g = Mathf.Abs(Physics.gravity.y) * _gravityMultiplier;
        float jumpVel = Mathf.Sqrt(2f * g * _jumpHeight);

        var vel = _rigidbody.linearVelocity;
        vel.y = jumpVel;
        _rigidbody.linearVelocity = vel;

        _bufferCounter = 0f;
        _coyoteCounter = 0f;
        _lockCounter = _jumpLockTime;
        IsGrounded = false;
        _airTime = 0f;

        _animator.ResetTrigger(LandHash);
        _animator.SetTrigger(JumpHash);
    }

    void OnLand()
    {
        if (_airTime >= _minAirTimeForLanding)
        {
            _animator.ResetTrigger(JumpHash);
            _animator.SetTrigger(LandHash);
            _landCounter = _landLockTime;
        }

        _airTime = 0f;
    }

    private void OnDrawGizmosSelected()
    {
        if (_groundCheck == null) return;
        Gizmos.color = IsGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(_groundCheck.position, _groundRadius);
    }
}
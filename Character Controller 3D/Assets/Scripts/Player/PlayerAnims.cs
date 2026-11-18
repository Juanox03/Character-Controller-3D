using UnityEngine;

public class PlayerAnims : MonoBehaviour
{
    [SerializeField] Animator _animator;
    [SerializeField] float _smoothTime;
    [SerializeField] float _walkValue;
    [SerializeField] float _runValue;
    float _targetValue;

    static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Update()
    {
        _animator.SetFloat(SpeedHash, _targetValue, _smoothTime, Time.deltaTime);
    }

    public void SetMoveInput(Vector2 input, bool isRunning)
    {
        float magnitude = Mathf.Clamp01(input.magnitude);

        if (magnitude < 0.01f)
            _targetValue = 0f;
        else
            _targetValue = isRunning ? _runValue : _walkValue;
    }
}
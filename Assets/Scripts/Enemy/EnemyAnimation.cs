using UnityEngine;

public class EnemyAnimation : MonoBehaviour
{
    private Animator _animator;

    private void Awake() => _animator = GetComponent<Animator>();
    
    private static readonly int Idle = Animator.StringToHash("Idle");
    private static readonly int Move = Animator.StringToHash("Walk");
    private static readonly int Attack = Animator.StringToHash("Attack");
    private static readonly int X = Animator.StringToHash("X");
    private static readonly int Y = Animator.StringToHash("Y");
    
    [SerializeField] private float attackTime; // 0.4333f
    private float _lockedTill;
    private int _currentState;

    public void UpdateAnimation(Vector2 lookDirection, bool attackPressed)
    {
        if (lookDirection != Vector2.zero)
        {
            _animator.SetFloat(X, lookDirection.x);
            _animator.SetFloat(Y, lookDirection.y);
        }

        var state = GetState();
        if (state == _currentState) return;

        _animator.Play(state);
        _currentState = state;
        return;
        
        int GetState()
        {
            if (Time.time < _lockedTill) return _currentState;

            if (attackPressed) return LockState(Attack, attackTime);
            return lookDirection != Vector2.zero ? Move : Idle;

            int LockState(int s, float t)
            {
                _lockedTill = Time.time + t;
                return s;
            }
        }
    }
}

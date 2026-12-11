using Input;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator _animator;
    private InputManager _inputManager;
    
    private void Start()
    {
        _animator = GetComponent<Animator>();
        _inputManager = GetComponent<InputManager>();
    }
    
    private static readonly int Idle = Animator.StringToHash("Idle");
    private static readonly int Move = Animator.StringToHash("Walk");
    private static readonly int LAttack = Animator.StringToHash("Light Attack");
    private static readonly int HAttack = Animator.StringToHash("Heavy Attack");
    private static readonly int X = Animator.StringToHash("X");
    private static readonly int Y = Animator.StringToHash("Y");
    
    [SerializeField] private float attackTime; // 0.4333f
    private float _lockedTill;
    private int _currentState;

    // ReSharper disable Unity.PerformanceAnalysis
    public void UpdateAnimation(Vector2 moveDirection, bool attackPressed)
    {
        if (moveDirection != Vector2.zero)
        {
            _animator.SetFloat(X, moveDirection.x);
            _animator.SetFloat(Y, moveDirection.y);
        }

        var state = GetState();
        if (state == _currentState) return;

        _animator.Play(state);
        _currentState = state;
        return;
        
        int GetState()
        {
            if (Time.time < _lockedTill) return _currentState;

            if (attackPressed) return LockState(LAttack, attackTime);
            if (_inputManager.AttackPressed2) return LockState(HAttack, attackTime);
            return moveDirection != Vector2.zero ? Move : Idle;

            int LockState(int s, float t)
            {
                _lockedTill = Time.time + t;
                return s;
            }
        }
        
        
    }
}

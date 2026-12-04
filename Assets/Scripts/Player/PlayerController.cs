using UnityEngine;

[RequireComponent(typeof(PlayerMovement), typeof(InputManager), typeof(PlayerAttack))]
public class PlayerController : MonoBehaviour
{
    private PlayerMovement _movement;
    private PlayerAttack _attack;
    private InputManager _input;
    private Vector2 movementInput;
    private PlayerAnimation _playerAnimation;
    
    

    private void Start()
    {
        _movement = GetComponent<PlayerMovement>();
        _attack = GetComponent<PlayerAttack>(); 
        _input = GetComponent<InputManager>();
        _playerAnimation = GetComponent<PlayerAnimation>();
    }

    private void Update()
    {
        _attack.UpdateAttack(_input.AttackPressed, _input.LookDirection);
        _playerAnimation.UpdateAnimation(_input.MoveDirection, _input.AttackPressed);
    }

    private void FixedUpdate()
    {
        _movement.UpdateMovement(_input.MoveDirection);
    }

   
}

using UnityEngine;

[RequireComponent(typeof(PlayerMovement), typeof(InputManager), typeof(Player1Attack))]
public class PlayerController : MonoBehaviour
{
    private PlayerMovement _movement;
    private Player1Attack _attack1;
    private Player2Attack _attack2;
    private InputManager _input;
    private Vector2 movementInput;
    private PlayerAnimation _playerAnimation;
    
    public Collider2D HorCollision;
    public Collider2D VerCollision;
    
    [Header("PlayerCharacter")]
    public bool _p1 = false;
    public bool _p2 = false;

    private void Start()
    {
        _movement = GetComponent<PlayerMovement>();
        if (_p1)
        {
            _attack1 = GetComponent<Player1Attack>();
        }
        else if (_p2)
        {
            _attack2 = GetComponent<Player2Attack>();
        }
        _input = GetComponent<InputManager>();
        _playerAnimation = GetComponent<PlayerAnimation>();
        
        HorCollision.enabled = true;
        VerCollision.enabled = false;
    }

    private void Update()
    {
        if (_p1)
        {
            _attack1.UpdateAttack(_input.AttackPressed);
        }
        else if (_p2)
        {
            _attack2.UpdateAttack(_input.AttackPressed, _input.LookDirection);
        }
        
        _playerAnimation.UpdateAnimation(_input.MoveDirection, _input.AttackPressed);

        if (_input.LookDirection == Vector2.left || _input.LookDirection == Vector2.right)
        {
            HorCollision.enabled = true;
            VerCollision.enabled = false;
        }
        else
        {
            HorCollision.enabled = false;
            VerCollision.enabled = true;
        }
    }

    private void FixedUpdate()
    {
        _movement.UpdateMovement(_input.MoveDirection);
    }

   
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements.InputSystem;

[RequireComponent(typeof(PlayerMovement), typeof(InputManager), typeof(Player1Attack))]
public class PlayerController : MonoBehaviour
{
    private PlayerMovement _movement;
    private Player1Attack _attack1;
    private Player2Attack _attack2;
    private InputManager _input;
    private Vector2 movementInput;
    private PlayerAnimation _playerAnimation;
   
    
     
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
        
    }
    
    

    private void Update()
    {
        if (_p1)
        {
            var lightAttack = _input.AttackPressed;
            Debug.Log($"light attack; {lightAttack}");
            _attack1.UpdateAttack(lightAttack);
            _attack1.UpdateAttack2(_input.AttackPressed2);
        }
        else if (_p2)
        {
            _attack2.UpdateAttack(_input.AttackPressed, _input.AttackPressed2, _input.LookDirection);
        }
        
        _playerAnimation.UpdateAnimation(_input.MoveDirection, _input.AttackPressed);
        
    }

    private void FixedUpdate()
    {
        _movement.UpdateMovement(_input.MoveDirection);
    }

    public void PauseGame()
    {
        SceneManager.LoadScene($"PauseMenu");
    }
}

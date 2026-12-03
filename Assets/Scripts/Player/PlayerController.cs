using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement), typeof(InputManager), typeof(PlayerAttack))]
public class PlayerController : MonoBehaviour
{
    private PlayerMovement _movement;
    private PlayerAttack _attack;
    private InputManager _input;
    private Vector2 movementInput;
    
    

    private void Start()
    {
        _movement = GetComponent<PlayerMovement>();
        _attack = GetComponent<PlayerAttack>(); 
        _input = GetComponent<InputManager>();
    }

    private void Update()
    {
        _attack.UpdateAttack(_input.AttackPressed, _input.LookDirection); 
    }

    private void FixedUpdate()
    {
        _movement.UpdateMovement(_input.MoveDirection);
    }

   
}

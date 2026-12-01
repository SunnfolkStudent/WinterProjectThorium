using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Multiplayer.PlayMode;
using Unity.Services.Lobbies.Models;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Users;

public class InputManager : MonoBehaviour
{
    #region Variables

    /*public MultiplayerInput MultiplayerInput { get; set; }*/
    private MultiplayerInput _inputSystemActions;
    
    public InputUser CurrentPlayer { get; set; }
    private InputUser _p1; 
    private InputUser _p2;
    public bool activeP1 = false;
    public bool activeP2 = false; 
    
    public Vector2 MoveDirection { get; private set; }
    public Vector2 LookDirection { get; private set; }
    public bool InteractPressed { get; private set; }
    public bool AttackPressed  { get; private set; }

    #endregion
    
    private void Awake()
    {
        _inputSystemActions =  new MultiplayerInput();
        var listenForUnpairedDeviceActivity = InputUser.listenForUnpairedDeviceActivity;
    }

    private void Start() => LookDirection = Vector2.right;

    private void OnEnable()
    {
        _inputSystemActions.Enable();
    }

    private void Update()
    {
        MoveDirection = SetMoveDirection();
        if (MoveDirection != Vector2.zero) LookDirection = MoveDirection; 
        
        InteractPressed = _inputSystemActions.Gameplay.Interact.WasPressedThisFrame();
        AttackPressed = _inputSystemActions.Gameplay.Attack.WasPressedThisFrame(); 
    }

    #region 8 DIR Movement
    
    // L, R, U, D, Lu, Ru, Ld, Rd; 
    private bool[] _DIR8 = { false, false, false, false, false, false, false, false };

    private readonly Vector2[] _moveDirection = {
        new Vector2(-1, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(0, -1),
        new Vector2(-.7f, .7f), new Vector2(.7f, .7f), new Vector2(-.7f, -.7f), new Vector2(.7f, -.7f) };
    
    [SerializeField] private List<Vector2> directions; // list to save the current direction; 
    
    private readonly float _stickDeadzone = 0.625f;

    private Vector2 SetMoveDirection()
    {
        #region Horizontal and Vertical Movement
        
        _DIR8[0] = _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().x < -_stickDeadzone ||
                   _inputSystemActions.Gameplay.Left.IsPressed(); 
        
        _DIR8[1] = _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().x < -_stickDeadzone ||
                   _inputSystemActions.Gameplay.Right.IsPressed(); 
        
        _DIR8[2] = _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().y < -_stickDeadzone ||
                   _inputSystemActions.Gameplay.Up.IsPressed(); 
        
        _DIR8[3] = _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().y < -_stickDeadzone ||
                   _inputSystemActions.Gameplay.Down.IsPressed(); 
        
        #endregion

        #region Diagonal Movement
        
        _DIR8[4] = _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().x < -_stickDeadzone && 
                   _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().y > _stickDeadzone ||
                   _inputSystemActions.Gameplay.Left.IsPressed() && 
                   _inputSystemActions.Gameplay.Up.IsPressed();
        
        _DIR8[5] = _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().x < -_stickDeadzone && 
                   _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().y > _stickDeadzone ||
                   _inputSystemActions.Gameplay.Right.IsPressed() && 
                   _inputSystemActions.Gameplay.Up.IsPressed();
        
        _DIR8[6] = _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().x < -_stickDeadzone && 
                   _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().y > _stickDeadzone ||
                   _inputSystemActions.Gameplay.Left.IsPressed() && 
                   _inputSystemActions.Gameplay.Down.IsPressed();
        
        _DIR8[7] = _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().x < -_stickDeadzone && 
                   _inputSystemActions.Gameplay.Move.ReadValue<Vector2>().y > _stickDeadzone ||
                   _inputSystemActions.Gameplay.Right.IsPressed() && 
                   _inputSystemActions.Gameplay.Down.IsPressed();
        #endregion

        for (int i = 0; i < _DIR8.Length; i++)
        {
            if (_DIR8[i] && !directions.Contains(_moveDirection[i]))
            {
                directions.Add(_moveDirection[i]);
            }
            else if (_DIR8[i] == false)
            {
                directions.Remove(_moveDirection[i]);
            }
        }
        return directions.Count > 0 ? directions.Last() : Vector2.zero; 
    }

    #endregion
    
    #region controller-binding

    private void FixedUpdate()
    {
        // binds controller to a player; 
        if (Gamepad.current.startButton.wasPressedThisFrame)
        {
            InputUser.PerformPairingWithDevice(Gamepad.current);
            UserJoins();
        }
        // binds keyboard to a player; 
        else if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            InputUser.PerformPairingWithDevice(Keyboard.current);
            UserJoins();
        }
    }

    #endregion

    #region user-joining logic

    private void UserJoins()
    {
        // if neither p1 nor p2 are active, p1 activates; 
        if (!activeP1 && !activeP2)
        {
            CurrentPlayer = _p1;
            print("player 1 joined");
        }
        // if p1 is active, p2 activates; 
        else if (activeP1)
        {
            CurrentPlayer = _p2;
            print("player 2 joined");
        }
        // if p2 is active, p1 activates; 
        else if (activeP2)
        {
            CurrentPlayer = _p1; 
            print("player 1 joined");   
        }
        // if both p1 and p2 are active, nothing will happen; 
        else if (activeP1 && activeP2)
        {
            print("both players are active");
        }
    }

    #endregion


    private void OnDisable()
    {
        _inputSystemActions.Disable(); 
    }
}

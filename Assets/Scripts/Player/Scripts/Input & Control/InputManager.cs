using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.SceneManagement;


namespace Input
{
    public class InputManager : MonoBehaviour
    {
        #region Variables

        private Vector2 InputMoveDirection;

        public Vector2 MoveDirection { get; private set; }
        public Vector2 LookDirection { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool AttackPressed { get; private set; }
        public bool AttackPressed2 { get; private set; }
        public bool PausePressed { get; private set; }
        public bool UnPausePressed { get; private set; }

        #endregion

        public void OnMove(InputAction.CallbackContext context)
        {
            InputMoveDirection = context.ReadValue<Vector2>();
        }

        public void OnInteract(InputAction.CallbackContext context)
        {
            InteractPressed = context.action.triggered;
        }

        public async void OnAttack(InputAction.CallbackContext context)
        {
            if (context.action.name != "Attack")
            {
                Debug.Log("Non-attack trigger");
                return;
            }

            Debug.Log("regular attack");
            switch (context.phase)
            {
                case InputActionPhase.Performed:
                    Debug.Log(context.action.name + $"performed");
                    if (context.interaction is TapInteraction)
                    {

                        AttackPressed = context.action.triggered;
                        await Awaitable.NextFrameAsync();
                        AttackPressed = false;
                    }

                    break;
                case InputActionPhase.Canceled:
                    Debug.Log(context.action.name + $"canceled");
                    if (context.interaction is SlowTapInteraction)
                    {

                        AttackPressed = context.action.triggered;
                    }

                    break;
            }
        }

        public async void OnHeavyAttack(InputAction.CallbackContext context)
        {
            Debug.Log("HHUHUUHUh");
            switch (context.phase)
            {
                case InputActionPhase.Performed:

                    if (context.interaction is SlowTapInteraction)
                    {
                        AttackPressed2 = context.action.triggered;
                        await Awaitable.NextFrameAsync();
                        AttackPressed2 = false;
                    }

                    break;
            }
        }

        private void Start() => LookDirection = Vector2.right;


        private void Update()
        {
            MoveDirection = SetMoveDirection();
            if (MoveDirection != Vector2.zero) LookDirection = MoveDirection;

        }


        #region 8 DIR Movement

        // L, R, U, D, Lu, Ru, Ld, Rd; 
        private bool[] _DIR8 = { false, false, false, false, false, false, false, false };

        private readonly Vector2[] _moveDirection =
        {
            new Vector2(-1, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(0, -1),
            new Vector2(-.7f, .7f), new Vector2(.7f, .7f), new Vector2(-.7f, -.7f), new Vector2(.7f, -.7f)
        };

        [SerializeField] private List<Vector2> directions; // list to save the current direction; 

        private readonly float _stickDeadzone = 0.625f;

        private Vector2 SetMoveDirection()
        {
            #region Horizontal and Vertical Movement

            _DIR8[0] = InputMoveDirection.x < -_stickDeadzone;

            _DIR8[1] = InputMoveDirection.x > _stickDeadzone;

            _DIR8[2] = InputMoveDirection.y > _stickDeadzone;

            _DIR8[3] = InputMoveDirection.y < -_stickDeadzone;

            #endregion

            #region Diagonal Movement

            _DIR8[4] = InputMoveDirection.x < -_stickDeadzone &&
                       InputMoveDirection.y > _stickDeadzone;

            _DIR8[5] = InputMoveDirection.x > _stickDeadzone &&
                       InputMoveDirection.y > _stickDeadzone;

            _DIR8[6] = InputMoveDirection.x < -_stickDeadzone &&
                       InputMoveDirection.y < -_stickDeadzone;

            _DIR8[7] = InputMoveDirection.x > _stickDeadzone &&
                       InputMoveDirection.y < -_stickDeadzone;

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

    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.SceneManagement;


public class InputManager : MonoBehaviour
{
    #region Variables

    private Vector2 InputMoveDirection;

    #region new attempt [w.i.p.]

    public int pauseScreensOpen = 0; 
    public bool isPaused; 
    public PlayerInput playerInput;
    [SerializeField] private GameObject pauseMenuPanel;

    
    // [/**/] is for reference only
 /*   public void TogglePause(InputAction.CallbackContext context)
    {
        if (!pauseMenuPanel.activeInHierarchy)
        {
            Time.timeScale = 0;
            playerInput.SwitchCurrentActionMap("UI");
            pauseMenuPanel.SetActive(true);
            InputSystem.settings.updateMode = 
                InputSettings.UpdateMode.ProcessEventsInDynamicUpdate;
            Debug.Log("Game Paused"); 
            //isPaused = true;
        }
        else if (pauseMenuPanel.activeInHierarchy)
        {
            Time.timeScale = 1;
            playerInput.SwitchCurrentActionMap("Player");
            pauseMenuPanel.SetActive(false);
            InputSystem.settings.updateMode = 
                InputSettings.UpdateMode.ProcessEventsInFixedUpdate; 
            Debug.Log("Game Unpaused");
        }
    }*/
    
    #endregion
    
    public Vector2 MoveDirection { get; private set; }
    public Vector2 LookDirection { get; private set; }
    public bool InteractPressed { get; private set; }
    public bool AttackPressed  { get; private set; }
    public bool AttackPressed2  { get; private set; }
    public bool PausePressed { get; private set; }
    public bool UnPausePressed { get; private set; }
    
    #endregion

    #region PauseScreenFunction
    
 /*   // calls on the pause function in InputSystem_Player
    public void OnPause(InputAction.CallbackContext context)
    { Debug.Log("pausing");
        LoadPauseScreen(); }  // loads pauseScreen; 

    public void OnUnPause(InputAction.CallbackContext context)
    { Debug.Log("unpausing");
        UnloadPauseScreen(); } // unloads pauseScreen; */


    private void FixedUpdate()
    {
        if (pauseScreensOpen > 1)
        {
            SceneManager.UnloadSceneAsync("PauseScreen"); 
            pauseScreensOpen++;
            Time.timeScale = 0f;
        }
        
        if ((Keyboard.current.escapeKey.isPressed) && (!isPaused))
        { LoadPauseScreen(); }
        else if ((Keyboard.current.escapeKey.isPressed) && (isPaused))
        {
            UnloadPauseScreen();
            pauseScreensOpen--; 
            Time.timeScale = 1f;
        }
    }

    // if the pauseButton is pressed, the pauseMenu loads as an addition to the current scene
    private void LoadPauseScreen()
    { if ((!isPaused) && pauseScreensOpen >= 0)
        { SceneManager.LoadScene("PauseScreen", LoadSceneMode.Additive); }
        pauseScreensOpen++;
        Debug.Log("Loading pause screen");
        playerInput.SwitchCurrentActionMap("UI");
        Time.timeScale = 0f;
        isPaused = true; }
    
    // if the pauseButton is pressed whilst the pauseMenu is loaded, the pauseMenu is unloaded
    private void UnloadPauseScreen()
    { if ((isPaused) && pauseScreensOpen <= 1)
        { SceneManager.UnloadSceneAsync("PauseScreen"); }
        pauseScreensOpen--; 
        Debug.Log("Unloading pause screen"); 
        playerInput.SwitchCurrentActionMap("Player");
        Time.timeScale = 1f; 
        isPaused = false; }
    
    #endregion
    
    
    
    public void OnMove(InputAction.CallbackContext context)
    {
        InputMoveDirection = context.ReadValue<Vector2>();
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        InteractPressed = context.action.triggered;
    }
    

    /*public void OnAttack(InputAction.CallbackContext context)
    {
        switch (context.phase)
        {
            case InputActionPhase.Performed:
                
                if (context.interaction is TapInteraction)
                {
                    AttackPressed = context.action.triggered;
                }
                break;
            
        }
    }*/

    public void OnHeavyAttack(InputAction.CallbackContext context)
    {
        Debug.Log("HHUHUUHUh");
        switch (context.phase)
        {
            case InputActionPhase.Performed:

                if (context.interaction is SlowTapInteraction)
                {
                    AttackPressed2 = context.action.triggered;
                }
                else if (context.interaction is TapInteraction)
                {
                    AttackPressed  = context.action.triggered;
                }
                break;
            
            case InputActionPhase.Canceled:
                if (context.interaction is SlowTapInteraction)
                {
                    AttackPressed = context.action.triggered;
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

    private readonly Vector2[] _moveDirection = {
        new Vector2(-1, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(0, -1),
        new Vector2(-.7f, .7f), new Vector2(.7f, .7f), new Vector2(-.7f, -.7f), new Vector2(.7f, -.7f) };
    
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
        
        _DIR8[6] =InputMoveDirection.x < -_stickDeadzone && 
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

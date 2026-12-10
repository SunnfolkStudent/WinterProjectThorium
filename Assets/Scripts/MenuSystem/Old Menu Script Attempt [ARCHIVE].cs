using UnityEngine;

public class OldMenuScriptAttemptARCHIVE : MonoBehaviour
{
    #region new attempt [w.i.p.]

    public int pauseScreensOpen = 0; 
    public bool isPaused; 
    //public PlayerInput playerInput;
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
  //          SceneManager.UnloadSceneAsync("PauseScreen"); 
            pauseScreensOpen++;
            Time.timeScale = 0f;
        }
        
   //     if ((Keyboard.current.escapeKey.isPressed) && (!isPaused))
        { LoadPauseScreen(); }
    //    else if ((Keyboard.current.escapeKey.isPressed) && (isPaused))
        {
            UnloadPauseScreen();
            pauseScreensOpen--; 
            Time.timeScale = 1f;
        }
    }

    // if the pauseButton is pressed, the pauseMenu loads as an addition to the current scene
    private void LoadPauseScreen()
    { if ((!isPaused) && pauseScreensOpen >= 0)
 //       { SceneManager.LoadScene("PauseScreen", LoadSceneMode.Additive); }
        pauseScreensOpen++;
        Debug.Log("Loading pause screen");
 //       playerInput.SwitchCurrentActionMap("UI");
        Time.timeScale = 0f;
        isPaused = true; }
    
    // if the pauseButton is pressed whilst the pauseMenu is loaded, the pauseMenu is unloaded
    private void UnloadPauseScreen()
    { if ((isPaused) && pauseScreensOpen <= 1)
   //     { SceneManager.UnloadSceneAsync("PauseScreen"); }
        pauseScreensOpen--; 
        Debug.Log("Unloading pause screen"); 
     //   playerInput.SwitchCurrentActionMap("Player");
        Time.timeScale = 1f; 
        isPaused = false; }
    
    #endregion
}

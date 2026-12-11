using System;
using MenuSystem;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuScript : PauseMenu
{
    #region MainMenu
    
    public void StartGame()
    { SceneManager.LoadScene("SampleScene"); print("Start Game"); }

    public void Settings()
    { SceneManager.LoadScene("NewSettings"); print("Open Settings"); }
    
    public void QuitGame()
    { Application.Quit(); print("Quit Game"); }
    
    #endregion

    #region PauseScreen
    
    // redundant; new pauseFunction in effect; => see "PauseMenu" script; 
  /*  public void PauseGame()
    { SceneManager.LoadScene("PauseScreen"); } */

  public void ResumeGame()
  { // redundant; new pauseFunction in effect; => see "PauseMenu" script; 
     /* SceneManager.LoadScene("SampleScene"); */
      pauseScreen.SetActive(false); }

    public void ReturnToMenu()
    { SceneManager.LoadScene("MainMenu"); }

    #endregion
    
    public GameObject tutorial;

    public void EnableTutorial()
    { tutorial.SetActive(true); 
        Time.timeScale = 0; }
    public void DisableTutorial()
    { tutorial.SetActive(false); 
        Time.timeScale = 1; } 
    
    
    
    #region Settings

    public void Volume()
    { AudioListener.volume = 1f; }

    public void BrowseSettingsWithController()
    {
        if (InputSystem.actions["GoBack"].inProgress)
        {
            
        }
    }
    
    #endregion
}

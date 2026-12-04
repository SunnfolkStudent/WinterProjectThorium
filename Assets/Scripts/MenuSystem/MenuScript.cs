using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class MenuScript : MonoBehaviour
{
    #region MainMenu
    
    public void StartGame()
    { SceneManager.LoadScene("SampleScene"); print("Start Game"); }

    public void Settings()
    { SceneManager.LoadScene("SettingsScene"); print("Open Settings"); }
    
    public void QuitGame()
    { Application.Quit(); print("Quit Game"); }
    
    #endregion
    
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

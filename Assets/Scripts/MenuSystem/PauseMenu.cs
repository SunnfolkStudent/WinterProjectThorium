using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MenuSystem
{
    public class PauseMenu : MonoBehaviour
    {
        public bool isPaused = false; 
        public bool inGame = true;
        
        // lets you set the parent GameObject that holds the Pause Screen; 
        [SerializeField] public GameObject pauseScreen;

        public void Awake()
        { pauseScreen.SetActive(false); } // deactivates the Pause Screen upon GameStart; 
        
        public void Update() // calls upon a potential input at every frame
        {
            if (inGame) 
            { if ((Gamepad.current.startButton.wasPressedThisFrame) && (!isPaused))
                { OnPause(); } // reads for a pauseKey; 
                else if ((Keyboard.current.escapeKey.wasPressedThisFrame) && (isPaused))
                { OnUnPause(); } // reads for an unPauseKey; 
                
                if ((Gamepad.current.startButton.wasPressedThisFrame) && (isPaused))
                { SceneManager.LoadScene("MainMenu", LoadSceneMode.Single); } } 

            if (SceneManager.GetActiveScene().name == "SampleScene")
            { inGame = true; } } // makes sure the script only works whilst inGame; 

        public void OnPause()
        { Time.timeScale = 0f; // freezes time; 
            isPaused = true; // makes it so OnPause only runs once; 
            pauseScreen.SetActive(true); } // activates the PauseMenu GameObject; 

        public void OnUnPause()
        { Time.timeScale = 1f; // unfreezes time; 
            isPaused = false; // makes it so OnUnPause only runs once;
            pauseScreen.SetActive(false); }  // deactivates the PauseMenu GameObject;   
    }
}

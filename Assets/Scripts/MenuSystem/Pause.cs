using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Input
{
    public class Pause : InputManager
    {
        public int pauseScreensOpen = 0;
        public bool isPaused;
        [SerializeField] private GameObject pauseMenuPanel;

        public void Update()
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            { DetectingInput(); }

            if (pauseScreensOpen <= 1) return; // if less than- or one is open, return; 
            pauseScreensOpen--; // else, remove 1 from the counter; 
            pauseMenuPanel.SetActive(false); // ...and deactivate the pauseMenu; 
        }

        private void DetectingInput()
        {
            if (isPaused)
            {
                print("unpausing");
                pauseMenuPanel.SetActive(false); // disables the PauseScreen; 
                Time.timeScale = 1f; // starts the GameTime;
                pauseScreensOpen--; 
                isPaused = false;
            }

            if (!isPaused)
            {
                print("pausing");
                pauseMenuPanel.SetActive(true); // enables the PauseScreen; 
                Time.timeScale = 0f; // stops the GameTime; 
                pauseScreensOpen++; 
                isPaused = true;
            }
        }
    }
}
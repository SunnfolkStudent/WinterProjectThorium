using System;
using MenuSystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MenuSystem
{
    public class MenuButtonWorkaroundForControllerScript : MenuScript
    {
        private void FixedUpdate()
        {
            // if not in MainMenu, [null]; 
            if (SceneManager.GetActiveScene().name != "MainMenu") return; 
            
            if (Gamepad.current.buttonWest.isPressed) // if westButton isPressed
            {
                StartGame();
            }
            else if ((Gamepad.current.buttonNorth.isPressed)) // if westButton isPressed
            {
                Settings(); 
            }
            else if ((Gamepad.current.buttonSouth.isPressed)) // if westButton isPressed
            {
                QuitGame();
            }
            else if ((Gamepad.current.buttonEast.isPressed))
            {
                
            }
        }
    }
}
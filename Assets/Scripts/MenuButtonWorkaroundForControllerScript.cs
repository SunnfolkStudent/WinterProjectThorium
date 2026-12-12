using System;
using MenuSystem;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MenuSystem
{
    public class MenuButtonWorkaroundForControllerScript : MenuScript
    {
        public GameObject tutorial;
        public void EnableTutorial() 
        { tutorial.SetActive(true); 
            Time.timeScale = 0; } 
        public void DisableTutorial() 
        { tutorial.SetActive(false); 
            Time.timeScale = 1; }
        
        
        
        private new void Update()
        {
            // if not in MainMenu, [null]; 
       //     if (SceneManager.GetActiveScene().name != "MainMenu") return; 
            
            if (Gamepad.current.buttonWest.isPressed) // if westButton isPressed
            { StartGame(); }
            else if (Gamepad.current.buttonNorth.isPressed) // if westButton isPressed
            { Settings(); }
            else if (Gamepad.current.buttonSouth.isPressed) // if westButton isPressed
            { QuitGame(); }
            
            // if tutorial is inactive;            
            else if ((Gamepad.current.buttonEast.isPressed) && !tutorial.activeSelf)
            { EnableTutorial(); }
            // if tutorial is active;
            else if ((Gamepad.current.buttonEast.isPressed) && tutorial.activeSelf)
            { DisableTutorial(); }
            
            
            
            if (Keyboard.current.hKey.isPressed) // if westButton isPressed
            { StartGame(); }
            else if (Keyboard.current.jKey.isPressed) // if westButton isPressed
            { Settings(); }
            else if (Keyboard.current.kKey.isPressed) // if westButton isPressed
            { QuitGame(); }
            
            // if tutorial is inactive; 
            else if ((Keyboard.current.lKey.isPressed) && !tutorial.activeSelf)
            { EnableTutorial(); }
            // if tutorial is active; 
            else if ((Keyboard.current.lKey.isPressed) && tutorial.activeSelf)
            { DisableTutorial(); }
        }
    }
}
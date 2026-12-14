using Healing;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class MonolithScript : PlayerHealth
    {
        public GameObject p1;
        public GameObject p2;
        
        public GameObject monolith;

        public new void OnTriggerStay2D(Collider2D collision)
        {
            if (CompareTag("Monolith") && (Keyboard.current.enterKey.wasPressedThisFrame || Gamepad.current.buttonWest.wasPressedThisFrame))
            { 
                Debug.Log("monolith script triggered"); 
                
                Resurrection(); // resurrects other player; 
                
                health = maxHealth; // fully heal players; 
            }
        }

        #region Resurrection
        
        private void Resurrection() // activates both players; 
        { p1.SetActive(true);
            p2.SetActive(true); }
        
        #endregion
    }
}
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Healing
{
    public class MonolithScript : PlayerHealth
    {
        public GameObject p1;
        public GameObject p2;
        
        public GameObject monolith;
        public GameObject activatedMonolith;
        
        private bool activeP1 = true;
        private bool activeP2 = false;

        public void OnTriggerStay2D(Collider2D collision)
        {
            if (CompareTag("Monolith"))
            {
                // if only p1 is alive, resurrect p2; 
                if (activeP1)
                { Debug.Log("monolith script triggered");
                    ResurrectionP2(); }

                // if only p2 is alive, resurrect p1;  
                else if (activeP2)
                { Debug.Log("monolith script triggered");
                    ResurrectionP1(); }
                
                // fully heal players; 
                Healing(); 
                
                monolith.SetActive(false);
                activatedMonolith.SetActive(true);
            }
        }

   /*     public void OnTriggerExit2D(Collider2D other)
        {
            if (CompareTag("ActivatedMonolith"))
            {
                monolith.SetActive(true);
                activatedMonolith.SetActive(false);
            }
        } */

        #region Resurrection
        
        public void ResurrectionP1()
        {
            // activates p1
            p1.SetActive(true);
            activeP1 = true;
        }

        public void ResurrectionP2()
        {
            // activates p2
            p2.SetActive(true);
            activeP2 = true;
        }
        
        #endregion
    }
}
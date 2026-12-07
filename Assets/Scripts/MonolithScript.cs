using System;
using UnityEngine;
using UnityEngine.InputSystem;


public class MonolithScript : InputManager
{
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (InputSystem.actions.FindAction("Interact") != null)
        {
            // if both players are alive, heal; 
            if ((activeP1) && (activeP2))
            {
                Healing(); 
            }
            // if only p1 is alive, resurrect p2; 
            else if ((activeP1) && (!activeP2))
            {
                ResurrectionP2();
            }
            // if only p2 is alive, resurrect p1; 
            else if ((!activeP1) && (activeP2))
            {
                ResurrectionP1();
            }
        }
    }

    public void ResurrectionP1()
    {
        
    }

    public void ResurrectionP2()
    {
        
    }

    public void Healing()
    {
        
    }
}

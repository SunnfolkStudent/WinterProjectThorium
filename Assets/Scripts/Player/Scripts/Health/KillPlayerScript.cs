using Healing;
using UnityEngine;
using UnityEngine.InputSystem;

public class KillPlayerScript : PlayerHealth
{
    public GameObject player;
    public GameObject deathScreen;
    
    public PlayerInput playerInput;
    
    public void Update()
    {
        print("working?");

        if (health <= 0)
        { player.SetActive(false); // deactivates the player; 
            deathScreen.SetActive(true); } // activates the deathScreen; 
    }
}

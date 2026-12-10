using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = System.Random;

namespace Healing
{

    public class PlayerHealth : MonoBehaviour, IDamageable
    {
        public int health;
        public int maxHealth;

        public GameObject deathScreen; 
        
        [SerializeField] public int healingProperty; // how much HealingItem heals the player; 


        private void Start()
        { health = maxHealth; }

        public void TakeDamage(int damage)
        { health -= damage;
            if (health <= 0)
            { transform.parent.parent.gameObject.SetActive(false); 
                print("Player is dead"); 
                deathScreen.SetActive(true); } // enables deathScreen; 
            Time.timeScale = 0; } // freezes time upon death; 

        public void Update()
        {
            if (Keyboard.current.oKey.wasPressedThisFrame)
            {
                Debug.Log("L is Real"); 
                deathScreen.SetActive(true); // enables deathScreen; 
                Time.timeScale = 0; // freezes time upon death; 
            }
            
            if (health <= 0)
            {
                deathScreen.SetActive(true); // enables deathScreen; 
                Time.timeScale = 0; // freezes time upon death;
            } 
        }
        
        

        #region Healing with Item on Ground

        // instantiates Healing; 
        public void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("HealingItem"))
            { Healing();
                Destroy(other.gameObject); }
        }

        // heals the player if currentHealth is less than maxHealth; else, currentHealth = maxHealth; 
        public void Healing()
        { if ((health + healingProperty) >= maxHealth)
            { health = maxHealth; }
            else
            { health += healingProperty; } }
        
        // if you press rightMouseButton within MonolithVicinity, you regain all health; 
        public void OnTriggerStay2D(Collider2D collision)
        { if ((collision.CompareTag("Monolith"))
              && Mouse.current.rightButton.wasPressedThisFrame)
            { health = maxHealth; } }

        #endregion

    }

}

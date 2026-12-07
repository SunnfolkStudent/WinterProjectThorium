using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public int health; 
    public int maxHealth;
    
    [SerializeField] public int healingProperty; // how much HealingItem heals the player; 
    
    
    private void Start()
    {
        health = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            print("Player is dead");
            this.transform.parent.parent.gameObject.SetActive(false);
        }
    }



    #region Healing with Item on Ground
    
    // instantiates Healing; 
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("HealingItem"))
        {
            Healing(); 
            Destroy(other.gameObject);
        }
    }
    
    // heals the player if currentHealth is less than maxHealth; else, it heals; 
    public void Healing()
    {
        if (health >= maxHealth)
        {
            health = maxHealth;
        }
        else
        {
            health += healingProperty;
        }
    }
    
    #endregion
    
}

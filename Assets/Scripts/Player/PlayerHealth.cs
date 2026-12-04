using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public int health; 
    public int maxHealth;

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
        }
    }

}

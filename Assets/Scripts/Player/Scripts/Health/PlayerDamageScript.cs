using UnityEngine;

public class PlayerDamageScript : MonoBehaviour
{
    public int damage;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<IDamageable>(out var target)&& other.gameObject.CompareTag("Enemy") )
        {
            target.TakeDamage(damage);
        }
        
    }
}

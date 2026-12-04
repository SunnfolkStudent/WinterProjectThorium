using UnityEngine;

public class EnemyArcherProjectile : MonoBehaviour
{
    private int _damage = 1;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<IDamageable>(out var target)&& other.gameObject.CompareTag("Player") )
        {
            target.TakeDamage(_damage);
            Destroy(gameObject);
        }
        
    }
}

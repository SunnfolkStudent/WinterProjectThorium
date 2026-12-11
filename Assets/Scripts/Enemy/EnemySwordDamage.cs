using UnityEngine;

public class EnemySwordDamage : MonoBehaviour
{
    [SerializeField] private int _damage = 2;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<IDamageable>(out var target) && other.gameObject.CompareTag("Player"))
        {
            target.TakeDamage(_damage);
        }
    }
}

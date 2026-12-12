using UnityEngine;

public class ExecutorSword : MonoBehaviour
{
    [SerializeField]private int _damage = 6;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<IDamageable>(out var target) && other.gameObject.CompareTag("Player"))
        {
            target.TakeDamage(_damage);
        }
    }
}

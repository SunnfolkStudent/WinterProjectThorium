using UnityEngine;

public class PlayerDamageScript : MonoBehaviour
{
    public int damage;
    public FMODUnity.EventReference f_fireball;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<IDamageable>(out var target)&& other.gameObject.CompareTag("Enemy") )
        {
            target.TakeDamage(damage);
            FMODUnity.RuntimeManager.PlayOneShotAttached(f_fireball, gameObject);
        }
        
    }
}

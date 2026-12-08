using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player2Attack : MonoBehaviour
{
    public GameObject projectile;
    public GameObject player2LightAttack;
    public float projectileSpeed;
    public float spawnTime;
    private float _spawnTimeCounter;
    private Vector2 _spawnPosition;
    [SerializeField] float _chargebar = 0;
    public bool attack;
    
    
    
    
    private Transform _transform;

    private void Awake()
    {
        _transform = GetComponent<Transform>();
    }
    

    public void UpdateAttack(bool attackPressed, bool attackPressed2, Vector2 moveDirection)
    {
       
        
        /*if (attackPressed)
        {
            print("Hello");
            if (!(Time.time > _spawnTimeCounter)) return;
            _chargebar += Time.deltaTime;
            if (attackPressed)
            {
                _chargebar = 0;
                player2LightAttack.SetActive(true);
                /*isAttacking = true;#1#
                //Animation
                //Sound effect
            }
            
            StartCoroutine(FireDelay(moveDirection));
        }

        IEnumerator FireDelay(Vector2 direction)
        {
            _spawnTimeCounter = Time.time + spawnTime;
            yield return new WaitForSeconds(0.17f); 
            var projectileClone = Instantiate(projectile, 
                UpdateSpawnPosition(), Quaternion.identity);

            projectileClone.TryGetComponent(out Rigidbody2D cloneRB); 
            cloneRB.linearVelocity = direction * projectileSpeed;
            
            var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            cloneRB.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            
            Destroy(projectileClone, 4f); 
        }

        Vector2 UpdateSpawnPosition()
        {
            _spawnPosition.x = _transform.localPosition.x + (moveDirection.x / 2); 
            _spawnPosition.y = _transform.localPosition.y + (moveDirection.y / 2);

            if (_spawnPosition == Vector2.zero)
            {
                _spawnPosition.x = _transform.localPosition.x + 0.5f; 
            }
            return _spawnPosition;
        }*/
    }
}

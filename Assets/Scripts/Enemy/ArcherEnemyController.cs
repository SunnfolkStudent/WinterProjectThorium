using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class ArcherEnemyController : MonoBehaviour, IDamageable
{
    #region VARIABLES
    
    [Header("Targets")]
    public Transform target1; // MUST have a trigger box that covers its centre
    public Transform target2;
    [SerializeField] private Transform targetTrue;
    
    [Header("Movement")]
    private Vector2 _velocity = Vector2.zero;
    public bool _canMove = true;
    
    [Header("Components")]
    private NavMeshAgent _agent;

    [Header("Ranges")] 
    [SerializeField] private float followRange = 8f;
    [SerializeField] private float attackRange = 6f;
    [SerializeField] private float fleeRange = 4f;

    [Header("Attack")] 
    [SerializeField] private float attackInterval;
    private float _attackIntervalCounter;
    private bool _isDead;
    public GameObject archerProjectile;
    public float projectileSpeed = 4f;

    [Header("Health")] 
    public int health;
    public int maxhealth;

    [Header("Audio")]
    public FMODUnity.EventReference f_attack;
    public FMODUnity.EventReference f_damage;
    #endregion
  
    public enum States
    {
        Follow,
        Attack,
        Flee,
        Idle
    }
    public States _state;
    
    private void Awake()
    {
        health = maxhealth;
        _agent = GetComponent<NavMeshAgent>();
        _state = States.Idle;
        _animator = GetComponent<Animator>();
    }
    private void OnEnable()
    {
        _agent.updateRotation = false;
        _agent.updatePosition = false;
        _agent.updateUpAxis = false;
        _isDead = false;
    }

    private Vector2 _playerDirection;
    private float _distance;
    private Vector2 _trueDir;
    
    private RaycastHit2D _hit;
    
    private Animator _animator;
    
    
    private void Update()
    {
        if (!_canMove) return;
        switch (_state)
        {
            case States.Follow:
                FollowState();
                break;
            case States.Flee:
                FleeState();
                break;
            case States.Attack:
                AttackState();
                break;
            case States.Idle:
                IdleState();
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        if (Vector2.Distance(target1.position, transform.position) > Vector2.Distance(target2.position, transform.position))
        {
            targetTrue = target2;
        }
        else
        {
            targetTrue = target1;
        }
        
        _playerDirection = targetTrue.position - transform.position;
        _distance = Vector2.Distance(transform.position, targetTrue.position);
        _trueDir = _playerDirection / _distance;
        // ReSharper disable once Unity.PreferNonAllocApi
        
        if (transform.position.x < targetTrue.position.x)
        {
            transform.localScale = new Vector2(1, 1);
        }
        else
        {
            transform.localScale = new Vector2(-1, 1);
        }
        
        UpdateAnimations();
    }

    public bool hasLineOfSight;
    
    private void FixedUpdate()
    {
        _hit = Physics2D.Raycast(transform.position, _trueDir, Mathf.Infinity);
        if (_hit.collider == null) return;
        
        hasLineOfSight = _hit.collider.CompareTag("Player");
    }


    #region STATE-FUNCTIONS
    private void FollowState()
    {
        SetMovement(targetTrue.position);

        #region SET-STATE
       
        if (_hit && (Vector2.Distance(targetTrue.position, transform.position) < attackRange && hasLineOfSight))
        {
            _agent.enabled = false;
            _state = States.Attack;
        }
        else if (Vector2.Distance(targetTrue.position, transform.position) < fleeRange)
        {
            _agent.enabled = true;
            _state = States.Flee;
        }

        #endregion
    }

    private void AttackState()
    {
        _animator.SetBool("Attacking", true);
        if (_attackIntervalCounter < Time.time)
        {
            FMODUnity.RuntimeManager.PlayOneShotAttached(f_attack, gameObject);
            _attackIntervalCounter = Time.time + attackInterval;
            
            var projectileClone = Instantiate(archerProjectile, transform.position, Quaternion.identity);
            
            projectileClone.TryGetComponent(out Rigidbody2D PRB);
            PRB.linearVelocity = _playerDirection * projectileSpeed;
            
            var angle = Mathf.Atan2(_playerDirection.y, _playerDirection.x) * Mathf.Rad2Deg;
            PRB.transform.rotation = Quaternion.Euler(0, 0, angle);
            
            Destroy(projectileClone, 4f);
            _animator.SetBool("Attacking", false);
        }
        
        
        #region SET-STATE
        if (Vector2.Distance(targetTrue.position, transform.position) > followRange || !hasLineOfSight)
        {
            _agent.enabled = true;
            _state = States.Follow;
            _animator.SetBool("Attacking", false);
        }
        else if (Vector2.Distance(targetTrue.position, transform.position) < fleeRange)
        {
            _agent.enabled = true;
            _state = States.Flee;
            _animator.SetBool("Attacking", false);
        }
       
        #endregion
        
    }

    private void FleeState()
    {
        Vector3 direction = transform.position - targetTrue.position;
        Vector3 newPosition = transform.position + direction;
        
        SetMovement(newPosition);

        #region SET-STATE
        
        if (Vector2.Distance(targetTrue.position, transform.position) > attackRange)
        {
            _agent.enabled = false;
            _state = States.Attack;
        }
        else if (Vector2.Distance(targetTrue.position, transform.position) > followRange)
        {
            _agent.enabled = true;
            _state = States.Follow;
        }
        #endregion
    }

    private void IdleState()
    {
        if (Vector2.Distance(targetTrue.position, transform.position) < followRange)
        {
            _state = States.Follow;
            _agent.enabled = true;
        }

    }
    
    
    #endregion
    
    public void TakeDamage(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            StartCoroutine(Death());
        }
    }
    
    private void SetMovement(Vector3 target)
    {
        // Set end goal for agent movement
        _agent.SetDestination(target);
        
        // Smoothly move towards next position in chain towards end goal
        transform.position = Vector2.SmoothDamp(transform.position,_agent.nextPosition, ref _velocity, 0.1f);
    }
    private void ResetAgent(bool setValue)
    {
        _agent.enabled = setValue;
        _canMove = setValue;
    }

    private void UpdateAnimations()
    {
        _animator.SetBool("Moving", _velocity.magnitude > 0);
        var directionNormalized = _trueDir.normalized;
        _animator.SetFloat("X", directionNormalized.x);
        _animator.SetFloat("Y", directionNormalized.y);
    }

    private IEnumerator Death()
    {
        _animator.Play("Death");
        yield return new WaitForSeconds(0.2f);
        Destroy(gameObject);
        
    }
    
    private void OnDrawGizmos()
    {
        Debug.DrawRay(transform.position, _trueDir, hasLineOfSight ? Color.green : Color.red);
    }
}
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SwordEnemyController : MonoBehaviour, IDamageable
{
    #region VARIABLES
    
    [Header("Targets")]
    public Transform target1; // MUST have a trigger box that covers its centre
    public Transform target2;
    [SerializeField] private Transform targetTrue;    
    
    [Header("Movement")]
    private Vector2 _velocity = Vector2.zero;
    public bool _canMove = true;
    public float moveSpeed;
    public float attackMoveSpeed;
    
    [Header("Components")]
    private NavMeshAgent _agent;

    [Header("Ranges")] 
    [SerializeField] private float followRange = 8f;
    [SerializeField] private float attackRange = 2f;
    

    [Header("Attack")] 
    [SerializeField] private float atkDuration;
    [SerializeField] private float attackInterval;
    private float _attackIntervalCounter;
    private float atkTimer;
    private bool _isDead;
    public Transform enemySwordAim;
    public GameObject enemySwordAttack;
    [SerializeField] bool isAttacking;
    
    [Header("Health")]
    public int health; 
    public int maxHealth;
    
    [Header("Sounds")]
    public FMODUnity.EventReference f_attack;
    public FMODUnity.EventReference f_damage;
    #endregion
    
    
    public enum States
    {
        Follow,
        Attack,
        Idle
    }
    public States _state;
    
    private void Awake()
    {
        health = maxHealth;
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
        enemySwordAim.rotation = Quaternion.LookRotation(Vector3.forward, _playerDirection * -1);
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
            _state = States.Attack;
            _agent.speed = attackMoveSpeed;
            isAttacking = true;
            

        }

        #endregion
    }

    private void AttackState()
    {
        SetMovement(targetTrue.position);

        if (_attackIntervalCounter < Time.time)
        {
            _attackIntervalCounter = Time.time + attackInterval;
            StartCoroutine(Attack());
        }


        #region SET-STATE
        
        if (Vector2.Distance(targetTrue.position, transform.position) > attackRange)
        {
            _state = States.Follow;
            _agent.speed = moveSpeed;
            StopCoroutine(Attack());
            _animator.SetBool("Attacking",  false);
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

    private IEnumerator Attack()
    {
        enemySwordAttack.SetActive(true);
        _animator.SetBool("Attacking",  true); 
        FMODUnity.RuntimeManager.PlayOneShotAttached(f_attack, gameObject);
        yield return new WaitForSeconds(atkDuration);
        enemySwordAttack.SetActive(false);
            
    }
    public void TakeDamage(int damage)
    {
        health -= damage;
        FMODUnity.RuntimeManager.PlayOneShotAttached(f_damage, gameObject);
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
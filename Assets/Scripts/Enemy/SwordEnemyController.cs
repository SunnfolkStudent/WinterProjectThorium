using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class SwordEnemyController : MonoBehaviour
{
    #region VARIABLES
    
    [Header("Targets")]
    public Transform _target; // MUST have a trigger box that covers its centre
    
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
    [SerializeField] private float attackInterval;
    private float _attackIntervalCounter;
    private bool _isDead;
    public Transform enemySwordAim;
    public GameObject enemySwordAttack;
    public float enemySwordAttackDuration;
    private float ESDurationReset;
    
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
        _agent = GetComponent<NavMeshAgent>();
        _state = States.Idle;
        ESDurationReset = enemySwordAttackDuration;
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
        
        _playerDirection = _target.position - transform.position;
        _distance = Vector2.Distance(transform.position, _target.position);
        _trueDir = _playerDirection / _distance;
        enemySwordAim.rotation = Quaternion.LookRotation(Vector3.forward, _playerDirection * -1);
        // ReSharper disable once Unity.PreferNonAllocApi
        
        
        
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
        SetMovement(_target.position);

        #region SET-STATE
       
        if (_hit && (Vector2.Distance(_target.position, transform.position) < attackRange && hasLineOfSight))
        {
            _state = States.Attack;
            _agent.speed = attackMoveSpeed;
        
        }

        #endregion
    }

    private void AttackState()
    {
        SetMovement(_target.position);

        if (_attackIntervalCounter < Time.time)
        {
            enemySwordAttackDuration = ESDurationReset;
            Attack();
            _attackIntervalCounter = Time.time + attackInterval;
        }

        #region SET-STATE
        
        if (Vector2.Distance(_target.position, transform.position) > attackRange)
        {
            _state = States.Follow;
            _agent.speed = moveSpeed;
        }

        return;
        
        void Attack()
        {
            if (enemySwordAttackDuration >= 0)
            {
                enemySwordAttack.SetActive(true);
                enemySwordAttackDuration  -= Time.deltaTime;
                return;
            }

            enemySwordAttack.SetActive(false);
            
        }

        #endregion
    }
    

    private void IdleState()
    {
        if (Vector2.Distance(_target.position, transform.position) < followRange)
        {
            _state = States.Follow;
            _agent.enabled = true;
        }
    }
    
    #endregion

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

    private void OnDrawGizmos()
    {
        Debug.DrawRay(transform.position, _trueDir, hasLineOfSight ? Color.green : Color.red);
    }
}
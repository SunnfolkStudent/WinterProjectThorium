using System;
using System.Collections;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.AI;

public class SwordEnemyController : MonoBehaviour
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
    private bool isAttacking;
    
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
        }
        
        #endregion
    }

    /*private void OnAttack()
    {
        if (!isAttacking)
        {
            enemySwordAttack.SetActive(true);
            isAttacking = true;
            atkCD = true;
            //Animation
            
        }
    }*/

    /*private void CheckMeleeTimer()
    {
        if (isAttacking)
        {
            atkTimer += Time.deltaTime;
            if (atkTimer >= atkDuration)
            {
                atkTimer = 0;
                isAttacking = false;
                atkCD = false;
                enemySwordAttack.SetActive(false);
            }
        }
    }*/
    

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
            //Animation
            //Attack sound
            yield return new WaitForSeconds(atkDuration);
            enemySwordAttack.SetActive(false);
            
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

    private void OnDrawGizmos()
    {
        Debug.DrawRay(transform.position, _trueDir, hasLineOfSight ? Color.green : Color.red);
    }
}
using System;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField]
    private Player player;

    [SerializeField]
    private EnemyStats stats;

    [SerializeField]
    private EnemyAIState initAIState;

    [SerializeField]
    private LayerMask playerLayer;

    private EnemyAIState currentAIState;

    private IState currentState;

    void Awake()
    {
        FindPlayerObject();
        LevelManager.OnLevelLoaded += FindPlayerObject;
        if (stats == null)
        {
            stats = GetComponent<EnemyStats>();
        }
    }

    private void FindPlayerObject()
    {
        if (player == null)
        {
            player = GameObject.FindWithTag("Player").GetComponent<Player>();
        }
    }

    private void Start()
    {
        currentAIState = initAIState;
        EnterState();
    }
    

    private void Update()
    {
        if (player != null) 
        {
            EvaluateState();
            currentState.UpdateState();
        }
    }

    private void EnterState()
    {
        switch (currentAIState)
        {
            case EnemyAIState.Idle:
                currentState = GetComponent<EnemyIdleState>(); 
                break;
            case EnemyAIState.Patrol:
                currentState = GetComponent<PatrolState>();
                break;
            case EnemyAIState.Chase:
                currentState = GetComponent<ChaseState>();
                break;
            case EnemyAIState.Attack:
                currentState = GetComponent<AttackState>();
                break;
            case EnemyAIState.None:
            default:
                Debug.LogError($"Current AI State {currentAIState} not handled yet!");
                break;
        }

        currentState.Enter();
    }

    private void EvaluateState()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
        if (distanceToPlayer > stats.ChasingRange)
        {
            if (initAIState == EnemyAIState.Idle) 
            {
                if (currentAIState != EnemyAIState.Idle) 
                {
                    currentAIState = EnemyAIState.Idle;
                    EnterState();
                }
            }

            else
            {
                if (currentAIState != EnemyAIState.Patrol)
                {
                    currentAIState = EnemyAIState.Patrol;
                    EnterState();
                }
            }
        }

        else if (distanceToPlayer <= stats.ChasingRange && distanceToPlayer > stats.AttackRange)
        {
            if (currentAIState != EnemyAIState.Chase)
            {
                currentAIState = EnemyAIState.Chase;
                EnterState();
            }
        }

        else if (distanceToPlayer <= stats.AttackRange)
        {
            if (currentAIState != EnemyAIState.Attack)
            {
                currentAIState = EnemyAIState.Attack;
                EnterState();
            }
        }

        else 
        {
            currentAIState = EnemyAIState.Patrol;
            EnterState();
        }
    }

    public void ResetEnemyAIOnNoWaypointsProvided()
    {
        if (initAIState != EnemyAIState.Idle)
        {
            Debug.LogWarning($"No waypoints on {gameObject.name} provided. Enemy will be reset to idle");
            initAIState = EnemyAIState.Idle;
            currentAIState = EnemyAIState.Idle;
            EnterState();
        }
    }
}

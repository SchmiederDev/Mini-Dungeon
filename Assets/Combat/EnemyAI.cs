using System;
using System.Threading.Tasks;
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

    public EnemyAIState CurrentAIState { 

        private set
        {
            currentAIState = value;
            OnEnemyStateChanged?.Invoke(currentAIState);
        }
        get { return currentAIState; } 
    }

    public Action<EnemyAIState> OnEnemyStateChanged;    

    private IState currentState;

    private bool awaitStateReturn = false;

    void Awake()
    {
        FindPlayerObject();
        LevelManager.OnLevelLoaded += FindPlayerObject;
        if (stats == null)
        {
            stats = GetComponent<EnemyStats>();
        }
        stats.OnEnemyDamage += EnterHitState;
        stats.OnEnemyDying += EnterDyingState;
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
        CurrentAIState = initAIState;
        EnterState();
    }
    

    private void Update()
    {
        if (player != null) 
        {
            if (!awaitStateReturn) 
            {
                EvaluateState();
            }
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
            case EnemyAIState.Hit:
                currentState = GetComponent<EnemyHitState>();
                break;
            case EnemyAIState.Dying:
                currentState = GetComponent<EnemyDyingState>();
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
                if (CurrentAIState != EnemyAIState.Idle) 
                {
                    CurrentAIState = EnemyAIState.Idle;
                    EnterState();
                }
            }

            else
            {
                if (CurrentAIState != EnemyAIState.Patrol)
                {
                    CurrentAIState = EnemyAIState.Patrol;
                    EnterState();
                }
            }
        }

        else if (distanceToPlayer <= stats.ChasingRange && distanceToPlayer > stats.AttackRange)
        {
            if (CurrentAIState != EnemyAIState.Chase)
            {
                CurrentAIState = EnemyAIState.Chase;
                EnterState();
            }
        }

        else if (distanceToPlayer <= stats.AttackRange)
        {
            if (CurrentAIState != EnemyAIState.Attack)
            {
                CurrentAIState = EnemyAIState.Attack;
                EnterState();
            }
        }

        else 
        {
            CurrentAIState = EnemyAIState.Patrol;
            EnterState();
        }
    }

    private void EnterHitState()
    {
        awaitStateReturn = true;
        CurrentAIState = EnemyAIState.Hit;
        EnterState();        
    }

    private void EnterDyingState()
    {
        awaitStateReturn = true;
        CurrentAIState = EnemyAIState.Dying;
        EnterState();        
    }

    public void ReturnFromState()
    {
        awaitStateReturn = false;
        CurrentAIState = EnemyAIState.Idle;
        EnterState();
    }

    public void ResetEnemyAIOnNoWaypointsProvided()
    {
        if (initAIState != EnemyAIState.Idle)
        {
            Debug.LogWarning($"No waypoints on {gameObject.name} provided. Enemy will be reset to idle");
            initAIState = EnemyAIState.Idle;
            CurrentAIState = EnemyAIState.Idle;
            EnterState();
        }
    }

    private void OnDestroy()
    {
        LevelManager.OnLevelLoaded -= FindPlayerObject;
        stats.OnEnemyDamage -= EnterHitState;
        stats.OnEnemyDying -= EnterDyingState;
    }
}

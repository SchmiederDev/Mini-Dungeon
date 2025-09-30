using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PatrolState : BaseState, IState
{
    [SerializeField]
    private EnemyAI parentAI;

    [SerializeField]
    private string idleAnimationName;

    [SerializeField]
    private string patrolAnimationName;

    [SerializeField]
    private List<Waypoint> localWaypoints = new List<Waypoint>();
    private List<Vector3> waypoints = new List<Vector3>();

    [SerializeField]
    private bool shouldWait;

    [SerializeField]
    private float maxWaitingTime;

    [SerializeField, Range(0f, 1f)]
    private float switchDirectionProbability;

    private int currentWaypointIndex;
    private bool moveForward = true;
    private bool isPatrolling;
    private bool isWaiting;
    private float currentWaitingTime;

    protected override void Awake()
    {
        base.Awake();
        if (parentAI == null)
        {
            parentAI = GetComponent<EnemyAI>();
        }
    }

    private void Start()
    {
        TryLocalWaypoints();
        ConvertLocalWaypointsToWorldSpace();
    }

    private void TryLocalWaypoints()
    {

        if (localWaypoints != null && localWaypoints.Count > 1)
        {
            currentWaypointIndex = 0;
        }
        else
        {            
            parentAI.ResetEnemyAIOnNoWaypointsProvided();
        }
    }

    private void ConvertLocalWaypointsToWorldSpace()
    {
        List<Waypoint> localWayPoints = GetComponentsInChildren<Waypoint>().ToList();
        foreach (var localWayPoint in localWayPoints)
        {
            Vector3 worldPoint = localWayPoint.transform.TransformDirection(localWayPoint.transform.position);
            waypoints.Add(worldPoint);
        }
    }

    public void Enter()
    {
        agent.speed = stats.PatrolSpeed;        
        SetDestination();
        
        if (animator != null)
        {
            animator.Play(patrolAnimationName);
        }
    }

    public void UpdateState()
    {
        if (isPatrolling && agent.remainingDistance < 0.1f)
        {
            isPatrolling = false;

            if (shouldWait)
            {
                isWaiting = true;
                currentWaitingTime = 0;
                animator.Play(idleAnimationName);
            }
            else
            {
                NextWaypoint();
                SetDestination();
            }
        }

        if (isWaiting)
        {
            currentWaitingTime += Time.deltaTime;
            if (currentWaitingTime >= maxWaitingTime)
            {
                isWaiting = false;
                NextWaypoint();                
                SetDestination();
                animator.Play(patrolAnimationName);
            }
            //animator.SetFloat("Speed", 0);
        }
        else
        {
            //animator.SetFloat("Speed", stats.PatrolSpeed);
        }
    }

    private void NextWaypoint()
    {
        if (Random.Range(0.0f, 1.0f) <= switchDirectionProbability)
        {
            moveForward = !moveForward;
        }

        if (moveForward)
        {
            currentWaypointIndex++;
            if (currentWaypointIndex >= waypoints.Count)
            {
                currentWaypointIndex = 0;
            }
        }
        else
        {
            currentWaypointIndex--;
            if (currentWaypointIndex < 0)
            {
                currentWaypointIndex = waypoints.Count - 1;
            }
        }
    }

    private void SetDestination()
    {
        Vector3 target = waypoints[currentWaypointIndex];
        agent.destination = target;
        isPatrolling = true;
    }
}

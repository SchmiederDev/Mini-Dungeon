using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class PlayerAgent : MonoBehaviour
{
    [SerializeField]
    private NavMeshAgent agent;

    [SerializeField]
    private Player mPlayer;

    public bool IsMoving { get; private set; } = false;

    public Action OnPathInvalid;

    private void Awake()
    {
        if (agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }

        if (mPlayer == null)
        {
            mPlayer = GetComponent<Player>();
        }
    }

    private void Update()
    {
        if (IsMoving)
        {
            if (agent.remainingDistance <= 0.1f)
            {
                IsMoving = false;
            }
        }
    }

    public void MoveToTarget(Vector3 targetPosition)
    {
        agent.destination = targetPosition;
        IsMoving = true;        
    }

    public void Stop()
    {
        agent.isStopped = true;
        agent.SetDestination(transform.position);
        IsMoving = false;
    }

    public void EnableMovement()
    {
        agent.isStopped = false;
    }

    public void SetMovementSpeed(float speed, float acceleration, float angularSpeed)
    {
        agent.speed = speed;
        agent.acceleration = acceleration;
        agent.angularSpeed = angularSpeed;
    }

    public bool CheckPathValidity(Vector3 targetDestination)
    {
        var path = new NavMeshPath();
        bool pathValid = agent.CalculatePath(targetDestination, path);
        if (pathValid && path.status == NavMeshPathStatus.PathComplete)
        {
            return true;
        }
        return false;
    }
}

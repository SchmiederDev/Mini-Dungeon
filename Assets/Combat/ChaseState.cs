using UnityEngine;

public class ChaseState : BaseState, IState
{
    GameObject playerTarget;

    public void Enter()
    {
        //Debug.Log("Enemy is chasing");
        playerTarget = GameObject.FindWithTag("Player");
        agent.speed = stats.ChasingSpeed;
    }

    public void UpdateState()
    {
        agent.SetDestination(playerTarget.transform.position);
    }

}

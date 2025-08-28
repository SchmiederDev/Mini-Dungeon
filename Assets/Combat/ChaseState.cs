using UnityEngine;

public class ChaseState : BaseState, IState
{
    GameObject playerTarget;

    [SerializeField]
    private string chaseAnimationName;

    public void Enter()
    {
        //Debug.Log("Enemy is chasing");
        playerTarget = GameObject.FindWithTag("Player");
        agent.speed = stats.ChasingSpeed;
        animator.Play(chaseAnimationName);
    }

    public void UpdateState()
    {
        agent.SetDestination(playerTarget.transform.position);
    }

}

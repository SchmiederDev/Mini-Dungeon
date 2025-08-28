using UnityEngine;

public class EnemyIdleState : BaseState, IState
{
    [SerializeField]
    private string idleAnimationName;

    [SerializeField]
    private string walkAnimationName;

    private Vector3 originalPosition;

    private bool shouldTraverseBack = false;
    private bool isTraversingBack = false;

    protected override void Awake()
    {
        base.Awake();        
        originalPosition = transform.position;
    }

    public void Enter()
    {
        shouldTraverseBack = CheckDistanceToOriginalPosition();
        if (shouldTraverseBack) 
        {
            TraverseBack();
        }

        else
        {
            ReturnToIdle();
        }
    }

    public void UpdateState()
    {
        shouldTraverseBack = CheckDistanceToOriginalPosition();
        if (shouldTraverseBack) 
        {
            if (!isTraversingBack) 
            {
                TraverseBack();
            }
        }

        else
        {
            if (isTraversingBack)
            {
                ReturnToIdle();
            }
        }
    }

    private bool CheckDistanceToOriginalPosition()
    {
        float distance = Vector3.Distance(originalPosition, transform.position);
        if (distance >= 0.1f)
        {
            return true;
        }
        return false;
    }

    private void TraverseBack()
    {
        agent.speed = stats.PatrolSpeed;
        agent.SetDestination(originalPosition);
        animator.Play(walkAnimationName);
        isTraversingBack = true;
    }

    private void ReturnToIdle()
    {
        shouldTraverseBack = false;
        isTraversingBack = false;
        animator.Play(idleAnimationName);
    }
}

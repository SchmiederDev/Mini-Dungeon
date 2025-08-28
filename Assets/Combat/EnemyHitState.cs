using System.Collections;
using UnityEngine;

public class EnemyHitState : BaseState, IState
{
    [SerializeField]
    private string hitAnimationName;

    [SerializeField]
    private AnimationClip hitAnimationClip;

    private float animationPlayTime;

    [SerializeField]
    private EnemyAI parentAI;

    protected override void Awake()
    {
        base.Awake();
        if (parentAI == null )
        {
            parentAI = GetComponent<EnemyAI>();
        }
    }

    public void Enter()
    {
        if (!string.IsNullOrEmpty(hitAnimationName) && hitAnimationClip != null) 
        {
            agent.isStopped = true;
            animator.Play(hitAnimationName);
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            animationPlayTime = hitAnimationClip.length / stateInfo.speedMultiplier;
            StartCoroutine(WaitAnimationTime());
        }

        else
        {
            parentAI.ReturnFromState();
        }
    }

    public void UpdateState()
    {
        
    }

    private IEnumerator WaitAnimationTime()
    {
        yield return new WaitForSeconds(animationPlayTime);
        agent.isStopped = false;
        parentAI.ReturnFromState();
    }
}

using System.Collections;
using UnityEngine;

public class EnemyDyingState : BaseState, IState
{
    [SerializeField]
    private string deathAnimationName;

    [SerializeField]
    private AnimationClip deathAnimationClip;

    private float animationPlayTime;

    [SerializeField]
    private EnemyAI parentAI;

    protected override void Awake()
    {
        base.Awake();
        if (parentAI == null)
        {
            parentAI = GetComponent<EnemyAI>();
        }
    }

    public void Enter()
    {
        if (!string.IsNullOrEmpty(deathAnimationName) && deathAnimationClip != null) 
        {
            agent.isStopped = true;
            animator.Play(deathAnimationName);
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            animationPlayTime = deathAnimationClip.length / stateInfo.speedMultiplier;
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
        yield return new WaitForSecondsRealtime(animationPlayTime);
        stats.OnEnemyDeath?.Invoke();
        Destroy(gameObject);
    }
}

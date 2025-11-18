using UnityEngine;

public class PlayAnimationOnSpellTrigger : SpellTarget
{
    [SerializeField]
    private string animationName;

    [SerializeField]
    private Animator animator;

    private void Awake()
    {
        if (animator == null) 
        {
            animator = GetComponent<Animator>();
        }
    }

    protected override void OnSpellTrigger()
    {
        base.OnSpellTrigger();
        PlayAnimation();
    }

    private void PlayAnimation()
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (!stateInfo.IsName(animationName))
        {
            animator.Play(animationName);
        }
    }
}

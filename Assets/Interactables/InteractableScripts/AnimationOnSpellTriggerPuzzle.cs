using UnityEngine;

public class AnimationOnSpellTriggerPuzzle : SimpleSpellTriggeredPuzzle
{
    [SerializeField]
    private Animator mAnimator;

    [SerializeField]
    private string activationAnimationName;

    [SerializeField]
    private string deactivationAnimationName;

    protected override void Awake()
    {
        base.Awake();
        if (mAnimator == null )
        {
            mAnimator = GetComponent<Animator>();
        }
    }

    protected override void SolvePuzzle()
    {
        base.SolvePuzzle();

        if (SubscribeToActivation)
        {
            if (!string.IsNullOrEmpty(activationAnimationName))
            {
                mAnimator.Play(activationAnimationName);
            }
        }
    }

    protected override void ResetPuzzle()
    {
        base.ResetPuzzle();
        if (SubscribeToDeactivation) 
        {
            if (!string.IsNullOrEmpty(deactivationAnimationName))
            {
                mAnimator.Play(deactivationAnimationName);
            }
        }
    }
}

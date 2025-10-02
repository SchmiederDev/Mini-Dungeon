using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public class AnimatedMechanism : Mechanism
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private string activateAnimationName;

    [SerializeField]
    private string deactivateAnimationName;

    [SerializeField]
    private AudioSource activeSound;

    [SerializeField]
    private AudioSource inactiveSound;

    protected virtual void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    public override bool Activate()
    {
        if (base.Activate()) 
        {
            PlayActivateAnimation();
            return true;
        }
        
        return false;
    }

    public override bool Deactivate()
    {
        if (base.Deactivate())
        {
            PlayDeactivateAnimation();
            return true;
        }

        return false;        
    }

    private void PlayActivateAnimation()
    {
        if (!string.IsNullOrEmpty(activateAnimationName) && animator != null)
        {
            animator.Play(activateAnimationName);
        }

        if (activeSound != null && activeSound.clip != null)
        {
            activeSound.Play();
        }
    }

    private void PlayDeactivateAnimation()
    {
        if (!string.IsNullOrEmpty(deactivateAnimationName) && animator != null)
        {
            animator.Play(deactivateAnimationName);
        }

        if (inactiveSound != null &&inactiveSound.clip != null)
        {
            inactiveSound.Play();
        }
    }
}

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
            //Debug.Log($"Activating animated object {gameObject.name}");
            PlayActivateAnimation();
            return true;
        }
        
        return false;
    }

    public override bool Deactivate()
    {
        if (base.Deactivate())
        {
            //Debug.Log($"Activating animated object {gameObject.name}");
            PlayDeactivateAnimation();
            return true;
        }

        return false;        
    }

    private void PlayActivateAnimation()
    {
        if (!string.IsNullOrEmpty(activateAnimationName) && animator != null)
        {
            //Debug.Log($"Playing activation animation from {gameObject.name}");
            animator.Play(activateAnimationName);
        }

        
    }

    private void PlayDeactivateAnimation()
    {
        if (!string.IsNullOrEmpty(deactivateAnimationName) && animator != null)
        {
            //Debug.Log($"Playing activation animation from {gameObject.name}");
            animator.Play(deactivateAnimationName);
        }        
    }
}

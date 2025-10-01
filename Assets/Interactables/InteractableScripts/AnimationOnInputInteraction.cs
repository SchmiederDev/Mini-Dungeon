using UnityEngine;

public class AnimationOnInputInteraction : InputInteractable
{
    [SerializeField]
    private bool replay;

    private bool hasPlayedOnce = false;

    [SerializeField]
    private string animationName;

    [SerializeField] 
    private Animator animator;

    [SerializeField]
    private AudioSource sound;

    protected override void Awake()
    {
        base.Awake();
        if (animator == null ) 
        {
            animator = GetComponent<Animator>();
        }

        if (sound == null) 
        {
            sound = GetComponent<AudioSource>();
        }
    }

    protected override void Interact()
    {
        base.Interact();
        if (!hasPlayedOnce)
        {
            hasPlayedOnce = true;
            AnimateObject();
        }

        else 
        {
            if (replay) 
            {
                AnimateObject();
            }            
        }        
    }

    private void AnimateObject()
    {
        if (!string.IsNullOrEmpty(animationName) && animator != null)
        {
            animator.Play(animationName);
        }

        if (sound != null && sound.clip != null)
        {
            sound.Play();
        }
    }
}

using UnityEngine;

public class InteractionDisplay : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private string unanimatedAnimationName;
    
    [SerializeField]
    private string animatedAnimationName;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        InputInteractable.OnPlayerEnteredInteractableTrigger += PlayKeybindingAnimation;
        InputInteractable.OnPlayerExitInteractableTrigger += StopPlayingKeybindingAnimation;
        
    }

    private void OnDisable()
    {
        InputInteractable.OnPlayerEnteredInteractableTrigger -= PlayKeybindingAnimation;
        InputInteractable.OnPlayerExitInteractableTrigger -= StopPlayingKeybindingAnimation;
    }

    private void PlayKeybindingAnimation()
    {
        if (!string.IsNullOrEmpty(animatedAnimationName)) 
        { 
            animator.Play(animatedAnimationName);
        }        
    }

    private void StopPlayingKeybindingAnimation()
    {
        if (!string.IsNullOrEmpty(unanimatedAnimationName))
        {
            animator.Play(unanimatedAnimationName);
        }
    }
}

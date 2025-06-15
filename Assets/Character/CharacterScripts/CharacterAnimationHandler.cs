using UnityEngine;

public class CharacterAnimationHandler : MonoBehaviour
{
    [SerializeField]
    Animator animator;

    [SerializeField]
    private string IdleAnimationName;

    [SerializeField]
    private string WalkAnimationName;

    [SerializeField]
    private string RunAnimationName;

    private void Awake()
    {
        if (animator != null) 
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    public void SetAnimationState(CharacterState state)
    {
        switch (state) 
        {
            case CharacterState.Walk:
                animator.Play(WalkAnimationName);
                break;

            case CharacterState.Run:
                animator.Play(RunAnimationName);
                break;

            case CharacterState.Idle:
            default:
                animator.Play(IdleAnimationName);
                break;
        }
    }

}

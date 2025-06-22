using UnityEngine;

public class CharacterAnimationHandler : MonoBehaviour
{
    [SerializeField]
    Animator animator;

    [SerializeField]
    private SpellCastHandler spellHandler;

    [SerializeField]
    private string IdleAnimationName;

    [SerializeField]
    private string WalkAnimationName;

    [SerializeField]
    private string RunAnimationName;

    [SerializeField]
    private string instantSpellAnimationName;

    [SerializeField]
    private string raySpellAnimationName;

    [SerializeField]
    private string healingSpellAnimationName;

    [SerializeField]
    private string areaOfEffectAnimationName;

    [SerializeField]
    private string shieldSpellAnimationName;
        

    private void Awake()
    {
        if (animator == null) 
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (spellHandler == null) 
        {
            spellHandler = GetComponentInChildren<SpellCastHandler>();
        }

        spellHandler.onSpellCast += PlaySpellAnimation;
    }

    public void SetAnimationState(CharacterState state)
    {
        switch (state) 
        {
            case CharacterState.Cast:
                break;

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


    private void PlaySpellAnimation(SpellType type)
    {        
        switch (type)
        {
            case SpellType.Instant:
                animator.Play(instantSpellAnimationName);
                break;
            case SpellType.Ray:
                animator.Play(raySpellAnimationName);
                break;

            case SpellType.Healing:
                animator.Play(healingSpellAnimationName);
                break;

            case SpellType.AreaOfEffect:
                animator.Play(areaOfEffectAnimationName);
                break;

            case SpellType.Shield:
                animator.Play(shieldSpellAnimationName);
                break;

            case SpellType.None:
                break;

            default:
                break;
        }
    }



}

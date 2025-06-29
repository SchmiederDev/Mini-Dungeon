using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;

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
    private string rayStartAnimationName;

    [SerializeField]
    private string rayMaintainAnimationName;

    [SerializeField]
    private string healStartAnimationName;

    [SerializeField]
    private string healMaintainAnimationName;

    [SerializeField]
    private string areaOfEffectAnimationName;

    [SerializeField]
    private string shieldStartAnimationName;

    [SerializeField]
    private string shieldMaintainAnimationName;

    private bool isCasting = false;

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
                if (!isCasting)
                {
                    animator.Play(IdleAnimationName);
                }
                else
                {
                    StartCoroutine(WaitForAnimationFinish(IdleAnimationName));
                    isCasting = false;
                }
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
                if (!isCasting && !IsCurrentAnimation(rayStartAnimationName))
                {
                    animator.Play(rayStartAnimationName);
                    StartCoroutine(WaitForAnimationFinish(rayMaintainAnimationName));
                }
                break;

            case SpellType.Healing:
                if (!isCasting && !IsCurrentAnimation(healStartAnimationName))
                {
                    animator.Play(healStartAnimationName);
                    StartCoroutine(WaitForAnimationFinish(healMaintainAnimationName));
                }
                break;

            case SpellType.AreaOfEffect:
                animator.Play(areaOfEffectAnimationName);
                break;

            case SpellType.Shield:
                if (!isCasting && !IsCurrentAnimation(shieldStartAnimationName))
                {
                    animator.Play(shieldStartAnimationName);
                    StartCoroutine(WaitForAnimationFinish(shieldMaintainAnimationName));
                }
                break;

            case SpellType.None:
                break;

            default:
                break;
        }
        isCasting = true;
    }

    IEnumerator WaitForAnimationFinish(string nextAnimationName)
    {
        yield return new WaitForEndOfFrame();
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (isCasting && stateInfo.normalizedTime >= 1.0f)
        {
            animator.Play(nextAnimationName);
        }

        else
        {
            StartCoroutine(WaitForAnimationFinish(nextAnimationName));
        }
    }

    private bool IsCurrentAnimation(string animationName) 
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.IsName(animationName))
        {
            return true;
        }
        return false;
    }

}

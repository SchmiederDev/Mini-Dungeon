using System;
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
    private string idleAnimationName;

    [SerializeField]
    private string walkAnimationName;

    [SerializeField]
    private string runAnimationName;

    [SerializeField]
    private string attackAnimationName;

    [SerializeField]
    private string hitAnimationName;

    [SerializeField] 
    private string deathAnimationName;

    [SerializeField]
    private string respawnAnimationName;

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

    [SerializeField]
    private string onStaffAnimationName;

    private bool isCasting = false;

    public Action OnAnimationFinished;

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
                animator.Play(walkAnimationName);
                break;

            case CharacterState.Run:
                animator.Play(runAnimationName);
                break;
            case CharacterState.Attack:
                animator.Play(attackAnimationName);
                StartCoroutine(WaitForCurrentAnimationFinish());
                break;
            case CharacterState.Hit:
                animator.Play(hitAnimationName);
                StartCoroutine(WaitForCurrentAnimationFinish());
                break;
            case CharacterState.Dying:
                animator.Play(deathAnimationName);
                break;
            case CharacterState.Respawn:
                animator.Play(respawnAnimationName);
                StartCoroutine(WaitForCurrentAnimationFinish());
                break;

            case CharacterState.Idle:
            default:
                if (!isCasting)
                {
                    animator.Play(idleAnimationName);
                }
                else
                {
                    StartCoroutine(WaitForLastAnimationFinishOnCast(idleAnimationName));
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
                    StartCoroutine(WaitForLastAnimationFinishOnCast(rayMaintainAnimationName));
                }
                break;

            case SpellType.Healing:
                if (!isCasting && !IsCurrentAnimation(healStartAnimationName))
                {
                    animator.Play(healStartAnimationName);
                    StartCoroutine(WaitForLastAnimationFinishOnCast(healMaintainAnimationName));
                }
                break;

            case SpellType.AreaOfEffect:
                animator.Play(areaOfEffectAnimationName);
                break;

            case SpellType.Shield:
                if (!isCasting && !IsCurrentAnimation(shieldStartAnimationName))
                {
                    animator.Play(shieldStartAnimationName);
                    StartCoroutine(WaitForLastAnimationFinishOnCast(shieldMaintainAnimationName));
                }
                break;

            case SpellType.OnStaff:
                if (!isCasting && !IsCurrentAnimation(onStaffAnimationName))
                {
                    animator.Play(onStaffAnimationName);
                    StartCoroutine(WaitForLastAnimationFinishOnCast(onStaffAnimationName));
                }
                break;

            case SpellType.None:
                break;

            default:
                break;
        }
        isCasting = true;
    }
  

    // Does not properly work because speed is always 1 no matter what the setting in animator-controller
    IEnumerator WaitForAnimationFinish(AnimationClip clip)
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        float animationPlayTime = clip.length / stateInfo.speed;        
        yield return new WaitForSecondsRealtime(animationPlayTime);
        OnAnimationFinished?.Invoke();
    }

    IEnumerator WaitForCurrentAnimationFinish()
    {
        yield return new WaitForEndOfFrame();
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.normalizedTime >= 1.0f)
        {
            OnAnimationFinished?.Invoke();
        }

        else
        {
            StartCoroutine(WaitForCurrentAnimationFinish());
        }
    }

    IEnumerator WaitForLastAnimationFinish(string nextAnimationName)
    {
        yield return new WaitForEndOfFrame();
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.normalizedTime >= 1.0f)
        {
            animator.Play(nextAnimationName);
        }

        else
        {
            StartCoroutine(WaitForLastAnimationFinishOnCast(nextAnimationName));
        }
    }

    IEnumerator WaitForLastAnimationFinishOnCast(string nextAnimationName)
    {
        yield return new WaitForEndOfFrame();
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (isCasting && stateInfo.normalizedTime >= 1.0f)
        {
            animator.Play(nextAnimationName);
        }

        else
        {
            StartCoroutine(WaitForLastAnimationFinishOnCast(nextAnimationName));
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

    private void OnDestroy()
    {
        spellHandler.onSpellCast -= PlaySpellAnimation;
    }

}

using UnityEngine;

[RequireComponent (typeof(SpellDestructible))] 
public class DestructibleAnimationTrigger : MonoBehaviour
{
    [SerializeField]
    private Animator animator;

    [SerializeField]
    private string attackAnimationName;

    [SerializeField]
    private string destroyAnimationName;

    private SpellDestructible destructible;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        destructible = GetComponent<SpellDestructible>();
        destructible.OnAttack += PlayAnimationOnAttack;
        destructible.OnDestroy += PlayDestroyAnimation;

    }

    private void PlayAnimationOnAttack()
    {
        if (!string.IsNullOrEmpty(attackAnimationName)) 
        {
            animator.SetTrigger(attackAnimationName);
        }
    }

    private void PlayDestroyAnimation()
    {
        if (!string.IsNullOrEmpty(destroyAnimationName))
        {
            animator.SetTrigger(destroyAnimationName);
        }
    }

    private void OnDestroy()
    {
        destructible.OnAttack -= PlayAnimationOnAttack;
        destructible.OnDestroy -= PlayDestroyAnimation;
    }
}

using System.Collections;
using UnityEngine;

public class AttackState : BaseState, IState
{
    private CharacterValues charValues;

    private bool canAttack = true;

    [SerializeField]
    private string attackAnimationName;

    [SerializeField]
    private string attackCoolDownAnimationName;

    private bool isFirstAttack = true;

    public void Enter()
    {
        //Debug.Log("Enemy is attacking");
        isFirstAttack = true;
        agent.speed = stats.PatrolSpeed;
        charValues = GameObject.FindWithTag("Player").GetComponent<CharacterValues>();
    }

    public void UpdateState()
    {
        if (canAttack && charValues.PlayerIsAlive) 
        {
            animator.Play(attackAnimationName);
            canAttack = false;
            charValues.TakeDamage(stats.Damage);
            StartCoroutine(WaitAttackCooldown());            
        }
    }

    private IEnumerator WaitAttackCooldown()
    {
        if (!string.IsNullOrEmpty(attackCoolDownAnimationName) && !isFirstAttack)
        {
            animator.Play(attackCoolDownAnimationName);
        }
        yield return new WaitForSecondsRealtime(stats.AttackRate);
        canAttack = true;        
        isFirstAttack = false;
    }
}

using System.Collections;
using UnityEngine;

public class AttackState : BaseState, IState
{
    private CharacterValues charValues;

    private bool canAttack = true;

    public void Enter()
    {
        //Debug.Log("Enemy is attacking");
        agent.speed = stats.PatrolSpeed;
        charValues = GameObject.FindWithTag("Player").GetComponent<CharacterValues>();
    }

    public void UpdateState()
    {
        if (canAttack && charValues.PlayerIsAlive) 
        {
            canAttack = false;
            charValues.TakeDamage(stats.Damage);
            StartCoroutine(WaitAttackCooldown());
        }
    }

    private IEnumerator WaitAttackCooldown()
    {
        yield return new WaitForSecondsRealtime(stats.AttackRate);
        canAttack = true;
    }
}

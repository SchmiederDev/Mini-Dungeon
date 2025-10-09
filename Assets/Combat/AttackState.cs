using System.Collections;
using UnityEngine;

public class AttackState : BaseState, IState
{
    private CharacterValues charValues;
    private Player player;

    private bool canAttack = true;

    [SerializeField]
    private string attackAnimationName;

    [SerializeField]
    private string attackCoolDownAnimationName;

    private bool isFirstAttack = true;

    public void Enter()
    {
        isFirstAttack = true;
        agent.speed = stats.PatrolSpeed;
        GameObject player = GameObject.FindWithTag("Player");
        charValues = player.GetComponent<CharacterValues>();
        this.player = player.GetComponent<Player>();
    }

    public void UpdateState()
    {
        transform.LookAt(player.gameObject.transform);
        player.EngagePlayer(transform);
        if (canAttack && charValues.PlayerIsAlive && player.CurrentState != CharacterState.Attack) 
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

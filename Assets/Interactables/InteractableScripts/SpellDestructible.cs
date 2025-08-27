using System;
using System.Collections;
using UnityEngine;

public class SpellDestructible : SpellInteractable
{
    [SerializeField]
    private uint maximumHealthPoints;

    private int currentHealthPoints;

    private bool canTakeDamage = true;

    [SerializeField]
    private float deathTimeout;

    public Action OnAttack;
    public Action OnDestroy;

    private void Awake()
    {
        currentHealthPoints = (int)maximumHealthPoints;
    }

    protected override void SpellActionTriggered(GameObject triggeringObject, SpellArchetype incomingSpell)
    {
        base.SpellActionTriggered(triggeringObject, incomingSpell);

        if (canTakeDamage && incomingSpell.IsAttackSpell) 
        {
            SufferDamage(incomingSpell.EffectValue, incomingSpell.CastInterval);
        }
    }

    public void TakeDamage(int damage, float attackInertval)
    {
        if (canTakeDamage)
        {
            SufferDamage(damage, attackInertval);
        }
    }
    private void SufferDamage(int damage, float attackInterval)
    {
        int newHealthPoints = currentHealthPoints - damage;
        if (newHealthPoints > 0)
        {
            currentHealthPoints = newHealthPoints;
            Debug.Log("Spell Target " + gameObject.name + " suffered damage, HP: " + currentHealthPoints);
            canTakeDamage = false;
            OnAttack?.Invoke();
            StartCoroutine(WaitAttackInterval(attackInterval));
        }

        else 
        {
            currentHealthPoints = 0;
            OnDestroy?.Invoke();
            StartCoroutine(WaitDeathTimeout());
        }
    }

    private IEnumerator WaitAttackInterval(float interval)
    {
        yield return new WaitForSeconds(interval);
        canTakeDamage = true;
    }

    private IEnumerator WaitDeathTimeout() 
    { 
        yield return new WaitForSeconds(deathTimeout);
        Destroy(gameObject);
    }
}

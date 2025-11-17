
using System;
using System.Collections;
using UnityEngine;

public class SpellDestructible : SpellTarget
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

    protected override void OnSpellTrigger()
    {
        base.OnSpellTrigger();
        if (triggeringSpell.IsAttackSpell)
        {
            TakeDamage(triggeringSpell.EffectValue, triggeringSpell.CastInterval);
        }
    }

    public virtual void TakeDamage(int damage, float interval)
    {
        if (canTakeDamage)
        {
            SufferDamage(damage, interval);
        }
    }

    protected void SufferDamage(int damage, float interval)
    {
        int newHealthPoints = currentHealthPoints - damage;
        if (newHealthPoints > 0)
        {
            currentHealthPoints = newHealthPoints;
            //Debug.Log("Spell Target " + gameObject.name + " suffered damage, HP: " + currentHealthPoints);
            canTakeDamage = false;
            OnAttack?.Invoke();
            StartCoroutine(WaitAttackInterval(interval));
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

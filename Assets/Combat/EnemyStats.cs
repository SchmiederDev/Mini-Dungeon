using System;
using System.Collections;
using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    [SerializeField]
    private int maximumHealth;
    public int MaximumHealth => maximumHealth;

    [SerializeField]
    private float patrolSpeed;
    public float PatrolSpeed => patrolSpeed;

    [SerializeField]
    private float chasingSpeed;
    public float ChasingSpeed => chasingSpeed;

    [SerializeField]
    private float chasingRange;
    public float ChasingRange => chasingRange;

    [SerializeField]
    private float attackRate;
    public float AttackRate => attackRate;

    [SerializeField] 
    private float attackRange;
    public float AttackRange => attackRange;

    [SerializeField]
    private int damage;
    public int Damage => damage;

    [SerializeField]
    private bool immuneToWeaponDamage = false;

    [SerializeField]
    private SourceType[] sensitivities;

    [SerializeField, Range(1, 1000)]
    private int sensitivityDamageMultiplier = 2;

    [SerializeField]
    private SourceType[] immunities;

    private int currentHealth;
    public int CurrentHealth => currentHealth;

    public Action OnEnemyDamage;
    public Action OnEnemyDying;
    public Action OnEnemyDeath;

    private void Start()
    {
        currentHealth = maximumHealth;
    }

    public void TakeDamage(int damage, bool weaponDamage, SourceType damageType)
    {
        if (immuneToWeaponDamage && weaponDamage) 
        {
            Debug.Log("Target immune to simple weapon damage");
            return;
        }

        bool canTakeDamageFromSource = CheckCanTakeDamageFromSource(damageType);
        if (canTakeDamageFromSource)
        {
            ApplyDamage(DetermineEffectiveDame(damage, damageType));
        }

        else
        {
            Debug.Log($"Target immune to damge of type {damageType}");
        }
    }

    private void ApplyDamage(int damage)
    {
        int newHealthStatus = currentHealth - damage;
        if (newHealthStatus > 0)
        {
            currentHealth = newHealthStatus;
            Debug.Log($"Enemy {gameObject.name} HP: {currentHealth}");
            OnEnemyDamage?.Invoke();
        }

        else
        {
            currentHealth = 0;
            OnEnemyDying?.Invoke();
        }
    }

    private bool CheckCanTakeDamageFromSource(SourceType type)
    {
        if (immunities != null && immunities.Length > 0) 
        {
            SourceType immunity = Array.Find(immunities, element => element == type);
            int sourceTypeNumerical = (int)immunity;
            if (sourceTypeNumerical > 0)
            {
                return false;
            }

            else
            {
                return true;
            }
        }

        else
        {
            return true;
        }
    }

    private int DetermineEffectiveDame(int damage, SourceType type)
    {
        if (immunities != null && immunities.Length > 0)
        {
            SourceType immunity = Array.Find(immunities, element => element == type);
            int sourceTypeNumerical = (int)immunity;
            if (sourceTypeNumerical > 0)
            {
                int effectiveDamage = damage * sensitivityDamageMultiplier;
                return effectiveDamage;
            }

            else
            {
                return damage;
            }
        }

        else
        {
            return damage;
        }
    }
}

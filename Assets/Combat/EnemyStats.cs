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

    private int currentHealth;
    public int CurrentHealth => currentHealth;

    public Action OnEnemyDamage;
    public Action OnEnemyDying;
    public Action OnEnemyDeath;

    private void Start()
    {
        currentHealth = maximumHealth;
    }

    public void TakeDamage(int damage)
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
            Debug.Log("Enemy is dying");
            OnEnemyDying?.Invoke();
        }
    }
}

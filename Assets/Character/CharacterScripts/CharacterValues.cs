using System;
using System.Collections;
using UnityEngine;

public class CharacterValues : MonoBehaviour
{
    [SerializeField]
    private float walkingSpeed;
    public float WalkingSpeed => walkingSpeed;

    [SerializeField]
    private float walkingAngularSpeed;
    public float WalkingAngularSpeed => walkingAngularSpeed;

    [SerializeField]
    private float walkingAcceleration;
    public float WalkingAcceleration => walkingAcceleration;

    [SerializeField]
    private float runningSpeed;
    public float RunningSpeed => runningSpeed;

    [SerializeField]
    private float runningAcceleration;
    public float RunningAcceleration => runningAcceleration;

    [SerializeField]
    private float runningAngularSpeed;
    public float RunningAngularSpeed => runningAngularSpeed;

    [SerializeField]
    private int maximumHealthPoints;
    public int MaximumHealthPoints => maximumHealthPoints;

    private int currentHealthPoints;
    public int CurrentHealthPoints => currentHealthPoints;

    private bool playerIsAlive = true;
    public bool PlayerIsAlive => playerIsAlive;

    [SerializeField]
    private int maximumSourcePoints;
    public int MaximumSourcePoints => maximumSourcePoints;

    private int currentSourcePoints;
    public int CurrentSourcePoints => currentSourcePoints;

    private bool _isShieldActive = false;

    public bool IsShieldActive
    {  
        get 
        { 
            return _isShieldActive; 
        }

        set 
        {
            _isShieldActive = value;
            if (_isShieldActive)
            {
                OnShieldActivated?.Invoke();
            }
            else
            {
                OnShieldDeactivated?.Invoke();
            }
        }
    }

    [SerializeField]
    private float deathTimeout = 2.0f;
    public float DeathTimeout => deathTimeout;

    public Action OnSourceChanged;
    public Action OnHealthChanged;
    public Action OnMaxHealthChanged;
    public Action OnCharacterDamage;
    public Action OnCharacterDying;
    public Action OnCharacterDeath;

    public Action OnShieldActivated;
    public Action OnShieldDeactivated;

    private void Awake()
    {
        ResetCharacterValues();
        HealthPotion.OnHealthPotionDrink += Heal;
    }

    public void ResetCharacterValues()
    {
        currentHealthPoints = maximumHealthPoints;
        currentSourcePoints = maximumSourcePoints;
        playerIsAlive = true;
    }

    public void AddSourcePoints(int sourcePoints)
    {
        int newSourceAmount = currentSourcePoints + sourcePoints;
        if (newSourceAmount <= MaximumSourcePoints)
        {
            currentSourcePoints = newSourceAmount;
        }
        else
        {
            currentSourcePoints = maximumSourcePoints;
        }
        OnSourceChanged?.Invoke();
    }

    public bool SpendSourcePoints(int sourcePoints)
    {        
        int newSourceAmount = currentSourcePoints - sourcePoints;
        if (newSourceAmount >= 0)
        {
            currentSourcePoints = newSourceAmount;
            OnSourceChanged?.Invoke();
            return true;
        }
        return false;
    }

    public void TakeDamage(int damageAmount)
    {
        int newHealthAmount = currentHealthPoints - Mathf.Abs(damageAmount);
        if (newHealthAmount > 0) 
        {
            currentHealthPoints = newHealthAmount;
            OnHealthChanged?.Invoke();
            OnCharacterDamage?.Invoke();
        }

        else
        {
            currentHealthPoints = 0;
            OnHealthChanged?.Invoke();
            OnCharacterDying?.Invoke();
            playerIsAlive = false;
            StartCoroutine(WaitDeathTimeout());
        }
    }

    public void Heal(int hpAmount) 
    {
        int newHealthStatus = currentHealthPoints + Mathf.Abs(hpAmount);
        if (newHealthStatus > maximumHealthPoints)
        {
            newHealthStatus = maximumHealthPoints;
        }
        currentHealthPoints = newHealthStatus;
        OnHealthChanged?.Invoke();
    }

    private IEnumerator WaitDeathTimeout()
    {
        yield return new WaitForSecondsRealtime(deathTimeout);
        OnCharacterDeath?.Invoke();
    }

    public void AddHeart()
    {
        maximumHealthPoints++;
        OnMaxHealthChanged?.Invoke();
    }
}

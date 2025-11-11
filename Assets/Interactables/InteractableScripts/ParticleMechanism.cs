using UnityEngine;

public class ParticleMechanism : Mechanism
{
    [SerializeField]
    private ParticleSystem _particleSystem;

    private void Awake()
    {
        if (_particleSystem == null )
        {
            _particleSystem = GetComponentInChildren<ParticleSystem>();
        }

        if (IsActive)
        {
            _particleSystem.Play();
        }

        else
        {
            _particleSystem.Stop();
        }
    }

    public override bool Activate()
    {
        if (base.Activate())
        {
            _particleSystem.Play();
            return true;
        }

        return false;
    }

    public override bool Deactivate()
    {
        if (base.Deactivate()) 
        {
            _particleSystem.Stop();
            return true;
        }

        return false;        
    }
}

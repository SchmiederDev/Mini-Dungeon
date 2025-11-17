using UnityEngine;

public class Chimney : SourceTypeTriggeredObject
{
    [SerializeField]
    private ParticleSystem mainParticleSystem;

    [SerializeField]
    private ParticleSystem dust;

    [SerializeField]
    private ParticleSystem glow;

    [SerializeField]
    private float maxSteps;

    private float steps = 0;

    [SerializeField]
    private float psMainStartSizeStep = 0.5f;

    [SerializeField]
    private float psGlowStartSizeStep = 2f;

    [SerializeField]
    private Mechanism[] mechanisms;

    private void Awake()
    {
        dust.Stop();
    }

    protected override void OnSourceTrigger()
    {
        base.OnSourceTrigger();
        steps++;
        if (steps <= maxSteps )
        {
            IncreaseFire();
            if (steps == maxSteps) 
            {
                TriggerMechanisms();
            }
        }

        else
        {
            steps = maxSteps;
        }
        
    }

    private void IncreaseFire()
    {
        if (!dust.isPlaying)
        {
            dust.Play();
        }

        var mainMainModule = mainParticleSystem.main;
        float mainOldStartSize = mainMainModule.startSize.constant;
        mainMainModule.startSize = new ParticleSystem.MinMaxCurve(mainOldStartSize + psMainStartSizeStep);

        var glowMainModule = glow.main;
        float glowOldStartSize = glowMainModule.startSize.constant;
        glowMainModule.startSize = new ParticleSystem.MinMaxCurve(glowOldStartSize + psGlowStartSizeStep);
    }

    private void TriggerMechanisms()
    {
        if (mechanisms != null && mechanisms.Length > 0)
        {
            for (int i = 0; i < mechanisms.Length; i++)
            {
                TriggerMechanism(mechanisms[i]);
            }
        }
    }

    private void TriggerMechanism(Mechanism triggeredMechanism)
    {
        if (triggeredMechanism == null)
        {
            return;
        }

        if (!triggeredMechanism.IsActive)
        {
            triggeredMechanism.Activate();
            //Debug.Log("Activating " + triggeredMechanism.gameObject.name);
        }

        else
        {
            triggeredMechanism.Deactivate();
            //Debug.Log("Dectivating " + triggeredMechanism.gameObject.name);
        }
    }

}

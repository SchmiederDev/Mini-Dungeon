using UnityEngine;

public class EnemyMechanismTrigger : MonoBehaviour
{
    [SerializeField]
    private Mechanism[] mechanisms;

    [SerializeField]
    private EnemySpawner spawner;

    private void Awake()
    {
        if (spawner == null) 
        {
            Debug.LogWarning($"WARNING! No enemy spawner assigned on {gameObject.name}. {nameof(EnemyMechanismTrigger)} will self destruct.");
            Destroy(this);
            return;
        }

        spawner.OnAllEnmiesDied += TriggerMechanisms;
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

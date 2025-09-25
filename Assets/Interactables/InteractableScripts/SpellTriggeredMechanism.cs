using UnityEngine;

public class SpellTriggeredMechanism : SpellInteractable
{
    [SerializeField]
    private GameObject mechanism;

    protected override void SpellActionTriggered(GameObject triggeringObject, SpellArchetype incomingSpell)
    {
        base.SpellActionTriggered(triggeringObject, incomingSpell);
    }

    public void ActivateMechanism()
    {
        if (!gameObject.activeSelf)
        {
            mechanism.SetActive(true);
        }
    }
}

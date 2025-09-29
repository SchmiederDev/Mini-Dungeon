using UnityEngine;

public class HealthInteractable : Interactable
{
    [SerializeField, Range(0, 100)]
    private int healthAmount;

    protected override void Interact(GameObject triggeringObject)
    {
        base.Interact(triggeringObject);
        CharacterValues characterValues = triggeringObject.GetComponent<CharacterValues>();
        if (characterValues != null) 
        {
            characterValues.Heal(healthAmount);
            Destroy(gameObject);
        }
    }
}

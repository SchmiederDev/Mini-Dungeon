using UnityEngine;

public class TrapZone : Interactable
{
    [SerializeField]
    private int damage;

    protected override void Interact(GameObject triggeringObject)
    {
        base.Interact(triggeringObject);
        CharacterValues characterValues = triggeringObject.GetComponent<CharacterValues>();
        if (characterValues != null) 
        {
            characterValues.TakeDamage(damage);
        }
    }
}

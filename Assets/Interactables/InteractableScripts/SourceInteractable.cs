using UnityEngine;

public class SourceInteractable : Interactable
{
    [SerializeField, Range(0, 10000)]
    private int sourceAmount;

    protected override void Interact(GameObject triggeringObject)
    {
        base.Interact(triggeringObject);
        CharacterValues characterValues = triggeringObject.GetComponent<CharacterValues>();
        if (characterValues != null)
        {
            characterValues.AddSourcePoints(sourceAmount);
            Destroy(gameObject);
        }
    }
}

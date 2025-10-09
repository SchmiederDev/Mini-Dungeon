using UnityEngine;

public class SourceFountain : InputInteractable
{
    private CharacterValues character;

    [SerializeField]
    private int charges = 5;

    [SerializeField]
    private int chargeLoad = 25;

    protected override void Awake()
    {
        base.Awake();
        character = playerTransform.gameObject.GetComponent<CharacterValues>();
    }

    protected override void Interact()
    {
        base.Interact();
        if (CanSpendCharges()) 
        {
            charges--;
            character.AddSourcePoints(chargeLoad);
        }
    }

    private bool CanSpendCharges()
    {
        int newChargeAmount = charges - 1;
        if (newChargeAmount >= 0)
        {
            return true;
        }
        return false;
    }
}

using UnityEngine;

public class SourceFountain : InputInteractable
{
    private CharacterValues character;

    [SerializeField]
    private int charges = 5;

    [SerializeField]
    private int chargeLoad = 25;

    [SerializeField]
    private float maxHeight = 1f;

    [SerializeField]
    private float minHeight = 0f;

    private float stepHeight;

    private float currentHeight;

    [SerializeField]
    private Transform wellFill;

    protected override void Awake()
    {
        base.Awake();
        character = playerTransform.gameObject.GetComponent<CharacterValues>();
        stepHeight = maxHeight/ charges;
        currentHeight = maxHeight;
    }

    protected override void Interact()
    {
        base.Interact();
        if (CanSpendCharges()) 
        {
            charges--;
            character.AddSourcePoints(chargeLoad);
            currentHeight = charges * stepHeight;
            wellFill.localPosition = new Vector3(wellFill.localPosition.x, currentHeight, wellFill.localPosition.z);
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

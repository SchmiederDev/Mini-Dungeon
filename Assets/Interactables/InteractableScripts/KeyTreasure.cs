using UnityEngine;

public class KeyTreasure : InputInteractable
{
    protected override void Interact()
    {
        base.Interact();
        if (Inventory.Instance != null )
        {
            Inventory.Instance.AddKey();
            Destroy(this);
        }
    }
}

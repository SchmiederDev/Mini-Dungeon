using UnityEngine;

public class InputItemInteractable : InputInteractable
{
    [SerializeField]
    ItemData data;

    [SerializeField]
    private bool destroyOnCollect;

    public delegate bool OnItemCollected(ItemData data, GameObject source);
    public static OnItemCollected ItemCollected;

    protected override void Interact()
    {
        base.Interact();
        if (ItemCollected != null)
        {
            if (ItemCollected.Invoke(data, gameObject))
            {
                //Debug.Log("Added item successfully");
                if (destroyOnCollect)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}

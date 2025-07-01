using UnityEngine;

public class ItemInteractable : Interactable
{
    [SerializeField]
    ItemData data;

    public delegate bool OnItemCollected(ItemData data, GameObject source);
    public static OnItemCollected ItemCollected;

    protected override void Interact()
    {
        if (ItemCollected != null)
        {
            if (ItemCollected.Invoke(data, gameObject))
            {
                Destroy(gameObject);
            }
        }
    }
}

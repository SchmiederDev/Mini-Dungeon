using UnityEngine;

public class AdditionalHeartTreasure : InputInteractable
{
    [SerializeField]
    private CharacterValues playerValues;

    protected override void Awake()
    {
        base.Awake();

        if (playerValues == null)
        {
            playerValues = GameObject.FindGameObjectWithTag("Player").GetComponent<CharacterValues>();
        }
    }

    protected override void Interact()
    {
        base.Interact();
        if (playerValues != null) 
        {
            playerValues.AddHeart();
            Destroy(this);
        }
    }
}

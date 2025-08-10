using UnityEngine;

public class InputDialogueInteractable : InputInteractable
{
    [SerializeField]
    private string[] dialogueTexts;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Interact()
    {
        base.Interact();
        UserInterfaceManager.Instance.OpenDialogueWindow(dialogueTexts);
    }
}

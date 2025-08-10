using UnityEngine;
using UnityEngine.InputSystem;

public class UI_Input : MonoBehaviour
{
    [SerializeField, Header("Input Action Asset")]
    private InputActionAsset uiInputActionAsset;

    [SerializeField]
    private string uiActionMapName;

    [SerializeField]
    private string spellWindowActionName;

    [SerializeField]
    private string pauseActionName;

    [SerializeField]
    private string inventoryActionName;

    [SerializeField]
    private string continueActionName;

    private InputAction spellWindowAction;
    private InputAction continueAction;
    private InputAction cancelAction;
    private InputAction inventoryAction;

    public bool SpellWindowButtonPressed { get { return spellWindowAction.WasPressedThisFrame(); } }

    public bool ContinueActionPressed { get { return continueAction.WasPressedThisFrame(); } }
    public bool CancelActionPressed { get { return cancelAction.WasPressedThisFrame(); } }
    public bool InventoryButtonPressed { get { return inventoryAction.WasPressedThisFrame(); } }

    private void Awake()
    {
        InputActionMap inputActions = uiInputActionAsset.FindActionMap(uiActionMapName);
        spellWindowAction = inputActions.FindAction(spellWindowActionName);
        continueAction = inputActions.FindAction(continueActionName);
        cancelAction = inputActions.FindAction(pauseActionName);
        inventoryAction = inputActions.FindAction(inventoryActionName);
    }

    private void OnEnable()
    {
        spellWindowAction.Enable();
        continueAction.Enable();
        cancelAction.Enable();
        inventoryAction.Enable();
    }

    private void OnDisable()
    {
        spellWindowAction.Disable();
        continueAction.Disable();
        cancelAction.Disable();
        inventoryAction.Disable();
    }
}

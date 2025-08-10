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

    private InputAction spellWindowAction;
    private InputAction cancelAction;
    private InputAction inventoryAction;

    public bool SpellWindowButtonPressed { get { return spellWindowAction.WasPressedThisFrame(); } }

    public bool CancelActionPressed { get { return cancelAction.WasPressedThisFrame(); } }
    public bool InventoryButtonPressed { get { return inventoryAction.WasPressedThisFrame(); } }

    private void Awake()
    {
        InputActionMap inputActions = uiInputActionAsset.FindActionMap(uiActionMapName);
        spellWindowAction = inputActions.FindAction(spellWindowActionName);
        cancelAction = inputActions.FindAction(pauseActionName);
        inventoryAction = inputActions.FindAction(inventoryActionName);
    }

    private void OnEnable()
    {
        spellWindowAction.Enable();
        cancelAction.Enable();
        inventoryAction.Enable();
    }

    private void OnDisable()
    {
        spellWindowAction.Disable();
        cancelAction.Disable();
        inventoryAction.Disable();
    }
}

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
    private InputAction pauseAction;
    private InputAction inventoryAction;

    public bool SpellWindowButtonPressed { get { return spellWindowAction.WasPressedThisFrame(); } }

    public bool PauseButtonPressed { get { return pauseAction.WasPressedThisFrame(); } }
    public bool InventoryButtonPressed { get { return inventoryAction.WasPressedThisFrame(); } }

    private void Awake()
    {
        InputActionMap inputActions = uiInputActionAsset.FindActionMap(uiActionMapName);
        spellWindowAction = inputActions.FindAction(spellWindowActionName);
        pauseAction = inputActions.FindAction(pauseActionName);
        inventoryAction = inputActions.FindAction(inventoryActionName);
    }

    private void OnEnable()
    {
        spellWindowAction.Enable();
        pauseAction.Enable();
        inventoryAction.Enable();
    }

    private void OnDisable()
    {
        spellWindowAction.Disable();
        pauseAction.Disable();
        inventoryAction.Disable();
    }
}

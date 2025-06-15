using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField, Header("Input Action Asset")]    
    private InputActionAsset playerActionAsset;

    [SerializeField]
    private string playerActionMapName;

    [SerializeField]
    private string moveActionName;

    [SerializeField]
    private string mousePositionActionName;

    [SerializeField]
    private string mouseInteractionActionName;

    public InputAction moveAction;
    public InputAction mousePositionAction;
    public InputAction mouseInteractionAction;

    public Vector2 MousePosition {  get; private set; }
    public Vector2 MoveInput { get; private set; }

    public bool LeftMouseButtonClicked 
    { 
        get
        {
            return mouseInteractionAction.IsPressed();
        } 
    }

    private void Awake()
    {
        InputActionMap inputActions = playerActionAsset.FindActionMap(playerActionMapName);
        moveAction = inputActions.FindAction(moveActionName);
        mousePositionAction = inputActions.FindAction(mousePositionActionName);
        mouseInteractionAction = inputActions.FindAction(mouseInteractionActionName);        

        RegisterActions();
    }

    private void OnEnable()
    {
        moveAction.Enable();
        mousePositionAction.Enable();
        mouseInteractionAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        mousePositionAction.Disable();
        mouseInteractionAction.Disable();        
    }

    private void RegisterActions()
    {
        moveAction.performed += MovePerformed;
        moveAction.canceled += MoveCanceled;

        // Event something happened with the mouse, e. g. movement
        mousePositionAction.performed += MousePositionActionPerformed;
    }

    private void MovePerformed(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
    }

    private void MoveCanceled(InputAction.CallbackContext context)
    {
        MoveInput = Vector2.zero;
    }    

    // Context when did it happen? What did happen? Which phase? etc.
    private void MousePositionActionPerformed(InputAction.CallbackContext context)
    {
        MousePosition = context.ReadValue<Vector2>();
    }

}

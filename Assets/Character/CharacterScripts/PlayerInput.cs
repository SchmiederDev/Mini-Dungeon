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

    [SerializeField]
    private string rightMouseInteractionActionName;

    [SerializeField]
    private string attackActionName;

    [SerializeField]
    private string interactActionName;

    InputAction moveAction;
    InputAction mousePositionAction;
    InputAction mouseInteractionAction;
    InputAction rightMouseAction;
    InputAction attackAction;
    InputAction interactAction;

    public Vector2 MousePosition {  get; private set; }
    public Vector2 MoveInput { get; private set; }

    public bool LeftMouseButtonPressed 
    { 
        get
        {
            return mouseInteractionAction.IsPressed();
        } 
    }

    public bool LeftMouseButtonReleased
    {
        get 
        {
            return mouseInteractionAction.WasReleasedThisFrame();
        }
    }

    public bool RightMouseButtonPressed
    {
        get
        {
            return rightMouseAction.IsPressed();
        }
    }

    public bool RightMouseButtonReleased
    {
        get 
        {
            return rightMouseAction.WasReleasedThisFrame();
        }
    }

    public bool AttackButtonPressed
    {
        get 
        { 
            return attackAction.WasPressedThisFrame();
        }
    }

    public bool InteractButtonPressed
    {
        get { return interactAction.WasPressedThisFrame(); }
    }

    private void Awake()
    {
        InputActionMap inputActions = playerActionAsset.FindActionMap(playerActionMapName);
        moveAction = inputActions.FindAction(moveActionName);
        mousePositionAction = inputActions.FindAction(mousePositionActionName);
        mouseInteractionAction = inputActions.FindAction(mouseInteractionActionName);    
        rightMouseAction = inputActions.FindAction(rightMouseInteractionActionName);
        attackAction = inputActions.FindAction(attackActionName);
        interactAction = inputActions.FindAction(interactActionName); 

        RegisterActions();
    }

    private void OnEnable()
    {
        moveAction.Enable();
        mousePositionAction.Enable();
        mouseInteractionAction.Enable();
        rightMouseAction.Enable();
        attackAction.Enable();
        interactAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        mousePositionAction.Disable();
        mouseInteractionAction.Disable();
        rightMouseAction.Disable();
        attackAction.Disable();
        interactAction.Disable();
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

using System;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(CharacterValues))]
public class Player : MonoBehaviour
{
    [SerializeField]
    private bool mouseMoveActive = true;

    [SerializeField]
    private PlayerAgent playerAgent;

    [SerializeField]
    private CharacterValues characterValues;

    [SerializeField]
    private SpellCastHandler spellHandler;

    [SerializeField]
    private CharacterAnimationHandler characterAnimationHandler;

    [SerializeField]
    private LayerMask groundLayer;

    [SerializeField]
    private LayerMask spellTargetLayer;

    private Camera cam;

    private PlayerInput input;

    [SerializeField]
    private float walkingDistance = 0.5f;

    public Action<CharacterState> characterStateChanged;
    private CharacterState _currentState;
    public CharacterState CurrentState
    {
        private set
        {
            _currentState = value;
            characterStateChanged?.Invoke(_currentState);
        }

        get
        {
            return _currentState;
        }
    }
    
    void Awake()
    {
        input = GetComponent<PlayerInput>();
        cam = Camera.main;
        if (playerAgent ==  null)
        {
            playerAgent = GetComponent<PlayerAgent>();
        }

        if (characterValues == null) 
        {
            characterValues = GetComponent<CharacterValues>();
        }

        if (spellHandler == null)
        {
            spellHandler = GetComponent<SpellCastHandler>();
        }

        if (characterAnimationHandler == null)
        {
            characterAnimationHandler = GetComponent<CharacterAnimationHandler>();
        }

        CurrentState = CharacterState.Idle;        
        characterStateChanged += characterAnimationHandler.SetAnimationState;
        spellHandler.OnSpellEnded += ReturnToIdle;
        characterValues.OnHealthChanged += ShowHealth;
        characterValues.OnCharacterDeath += OnCharacterDeath;
    }

    // Update is called once per frame
    void Update()
    {
        if (mouseMoveActive)
        {
            MouseMove();   
        }

        else
        {
            KeyboardMove();
        }        

        if (input.InteractButtonPressed) 
        {
            Debug.Log("Interact was pressed");
            characterValues.TakeDamage(1);
        }

        if (!playerAgent.IsMoving && CurrentState != CharacterState.Cast)
        {
            CurrentState = CharacterState.Idle;
        }
        
    }

    private void MouseMove()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (input.LeftMouseButtonPressed)
        {
            CheckForMouseClickTargets();
        }

        if (input.LeftMouseButtonReleased)
        {
            if (CurrentState == CharacterState.Cast)
            {
                spellHandler.OnSpellEnded?.Invoke();
                CurrentState = CharacterState.Idle;
            }
        }

        if (input.RightMouseButtonPressed)
        {
            Debug.Log("RMB pressed");
        }

        if (input.RightMouseButtonReleased)
        {
            Debug.Log("RMB released");
        }
    }

    private void CheckForMouseClickTargets()
    {
        Ray ray = cam.ScreenPointToRay(input.MousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, spellTargetLayer))
        {
            // refine rotation later
            transform.LookAt(hit.point);

            if (characterValues.CurrentSourcePoints > 0)
            {
                CurrentState = CharacterState.Cast;                
                spellHandler.CastSpell(hit.collider.gameObject);
            }
        }

        if (Physics.Raycast(ray, out hit, 100f, groundLayer) && CurrentState != CharacterState.Cast)
        {
            DetermineMovementSpeed(hit.point);
            playerAgent.MoveToTarget(hit.point);
        }

        
    }

    private void DetermineMovementSpeed(Vector3 target)
    {
        float distance = Vector3.Distance(target, transform.position);

        if (distance < walkingDistance) 
        {
            playerAgent.SetMovementSpeed(characterValues.WalkingSpeed, characterValues.WalkingAcceleration, characterValues.WalkingAngularSpeed, distance);
            CurrentState = CharacterState.Walk;
        }

        else
        {
            playerAgent.SetMovementSpeed(characterValues.RunningSpeed, characterValues.RunningAcceleration, characterValues.RunningAngularSpeed, distance);
            CurrentState = CharacterState.Run;
        }
    }

    private void KeyboardMove()
    {
        Vector2 movementVector = input.MoveInput;

        Vector3 targetPosition = transform.position;
        targetPosition.x += movementVector.x;
        targetPosition.z += movementVector.y;
        playerAgent.MoveToTarget(targetPosition);
    }

    private void ReturnToIdle()
    {
        CurrentState = CharacterState.Idle;
    }

    private void ShowHealth()
    {
        Debug.Log("Character Health: " + characterValues.CurrentHealthPoints);
    }

    private void OnCharacterDeath()
    {
        Debug.Log("Chracter died");
    }
}

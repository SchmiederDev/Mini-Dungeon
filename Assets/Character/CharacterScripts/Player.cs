using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(PlayerInput))]
[RequireComponent(typeof(CharacterValues))]
public class Player : MonoBehaviour
{
    private Camera cam;

    [Header("Player Components")]
    [SerializeField]
    private PlayerInput input;

    [SerializeField]
    private PlayerAgent playerAgent;

    [SerializeField]
    private CharacterValues characterValues;
    public CharacterValues CharacterValues => characterValues;

    [SerializeField]
    private SpellCastHandler spellHandler;

    [SerializeField]
    private CharacterAnimationHandler characterAnimationHandler;

    [Header("Action Layer Masks")]
    [SerializeField]
    private LayerMask groundLayer;

    [SerializeField]
    private LayerMask spellTargetLayer;

    [Header("Character Settings")]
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

    private float respawnTime;

    public static Action OnInteractionActionPerformed;
    public static Action<bool> OnLockControls;
    private bool controlsLocked = false;
    
    void Awake()
    {        
        cam = Camera.main;        
        AscertainRequiredComponents();
        InitCharacterState();
        RegisterPlayerEvents();
        respawnTime = characterValues.DeathTimeout + Game.Instance.LevelManager.LoadingTime;
    }

    private void AscertainRequiredComponents()
    {
        if (input == null)
        {
            input = GetComponent<PlayerInput>();
        }

        if (playerAgent == null)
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
    }

    private void InitCharacterState()
    {
        CurrentState = CharacterState.Idle;        
    }

    private void RegisterPlayerEvents()
    {
        characterStateChanged += characterAnimationHandler.SetAnimationState;
        spellHandler.OnSpellEnded += ReturnToIdle;
        characterValues.OnCharacterDamage += EnterHitState;
        characterValues.OnCharacterDying += EnterDyingState;
        characterValues.OnCharacterDeath += OnCharacterDeath;
        OnLockControls += LockControls;
        characterAnimationHandler.OnAnimationFinished += ReturnToIdle;
        characterAnimationHandler.OnAnimationFinished += EnableControls;
        LevelManager.OnLevelLoading += DisableControls;
        LevelManager.OnLevelLoaded += SetPlayerOnLevelLoad;
    }

    private void UnRegisterPlayerEvents()
    {
        characterStateChanged -= characterAnimationHandler.SetAnimationState;
        spellHandler.OnSpellEnded -= ReturnToIdle;
        characterValues.OnCharacterDamage -= EnterHitState;
        characterValues.OnCharacterDying -= EnterDyingState;
        characterValues.OnCharacterDeath -= OnCharacterDeath;
        OnLockControls -= LockControls;
        characterAnimationHandler.OnAnimationFinished -= ReturnToIdle;
        characterAnimationHandler.OnAnimationFinished -= EnableControls;
        LevelManager.OnLevelLoading -= DisableControls;
        LevelManager.OnLevelLoaded -= SetPlayerOnLevelLoad;
    }

    // Update is called once per frame
    void Update()
    {
        if (!controlsLocked)
        {
            DetectMouseActions();
            DetectButtonInteraction();
            CheckIdleReturn();
        }
    }

    private void CheckIdleReturn()
    {
        if (!playerAgent.IsMoving && CurrentState != CharacterState.Cast && CurrentState != CharacterState.Attack)
        {
            ReturnToIdle();
        }
    }

    private void DetectMouseActions()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        OnLMBPressed();
        OnLMBReleased();
        OnRMBPressed();
        OnRMBReleased();
    }

    private void OnLMBPressed()
    {

        if (input.LeftMouseButtonPressed)
        {
            CheckForMouseClickTargets();
        }
    }

    private void OnLMBReleased()
    {
        if (input.LeftMouseButtonReleased)
        {
            if (CurrentState == CharacterState.Cast)
            {
                spellHandler.OnSpellEnded?.Invoke();
                CurrentState = CharacterState.Idle;
            }
        }
    }

    private void OnRMBPressed()
    {
        if (input.RightMouseButtonPressed) 
        {
            if (spellHandler.CurrentSpell.Archetype.IsPassiveEffect)
            {
                if (characterValues.CurrentSourcePoints > 0) 
                {
                    CurrentState = CharacterState.Cast;
                    spellHandler.CastSpell(gameObject);
                }

                else
                {
                    spellHandler.OnSpellEnded?.Invoke();
                }

                
            }


        }
    }

    private void OnRMBReleased()
    {
        if (input.RightMouseButtonReleased)
        {
            if (CurrentState == CharacterState.Cast)
            {
                spellHandler.OnSpellEnded?.Invoke();
                CurrentState = CharacterState.Idle;
            }
        }
    }

    private void CheckForMouseClickTargets()
    {
        Ray ray = cam.ScreenPointToRay(input.MousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100f, spellTargetLayer) && !spellHandler.CurrentSpell.Archetype.IsPassiveEffect)
        {
            OnSpellTargetHit(hit);
            return;
        }

        if (Physics.Raycast(ray, out hit, 100f, groundLayer))
        {
            OnGroundHit(hit);
        }
        
    }

    private void OnSpellTargetHit(RaycastHit hitTarget)
    {
        // refine rotation later
        transform.LookAt(hitTarget.point);

        if (characterValues.CurrentSourcePoints > 0 && !spellHandler.CurrentSpell.Archetype.IsPassiveEffect)
        {
            CurrentState = CharacterState.Cast;
            spellHandler.CastSpell(hitTarget.collider.gameObject);
        }
    }

    private void OnGroundHit(RaycastHit hitTarget)
    {
        if (CurrentState != CharacterState.Cast) 
        {
            if (playerAgent.CheckPathValidity(hitTarget.point))
            {
                EnterMovementState(hitTarget.point);
            }
        }
    }

    private void EnterMovementState(Vector3 destination)
    {
        DetermineMovementState(destination);
        SetAgentSpeedStateDependent();
        playerAgent.MoveToTarget(destination);
    }

    private void DetermineMovementState(Vector3 target)
    {
        float distance = Vector3.Distance(target, transform.position);

        if (distance < walkingDistance) 
        {            
            CurrentState = CharacterState.Walk;
        }

        else
        {            
            CurrentState = CharacterState.Run;
        }
    }

    private void SetAgentSpeedStateDependent()
    {
        if (CurrentState == CharacterState.Walk)
        {
            playerAgent.SetMovementSpeed(characterValues.WalkingSpeed, characterValues.WalkingAcceleration, characterValues.WalkingAngularSpeed);
        }

        else
        {
            playerAgent.SetMovementSpeed(characterValues.RunningSpeed, characterValues.RunningAcceleration, characterValues.RunningAngularSpeed);
        }
    }

    private void DetectButtonInteraction()
    {
        //KeyboardMove();
        OnInteractButtonPressed();
    }

    private void KeyboardMove()
    {
        Vector2 movementVector = input.MoveInput;

        Vector3 targetPosition = transform.position;
        targetPosition.x += movementVector.x;
        targetPosition.z += movementVector.y;
        playerAgent.MoveToTarget(targetPosition);
    }

    private void OnInteractButtonPressed()
    {
        if (input.AttackButtonPressed)
        {
            CurrentState = CharacterState.Attack;
        }

        if (input.InteractButtonPressed)
        {
            OnInteractionActionPerformed?.Invoke();
        }
    }

    private void EnterHitState()
    {
        controlsLocked = true;
        CurrentState = CharacterState.Hit;
    }

    private void EnterDyingState()
    {
        controlsLocked = true;
        CurrentState = CharacterState.Dying;
    }

    private void ReturnToIdle()
    {
        CurrentState = CharacterState.Idle;
    }

    private void OnCharacterDeath()
    {
        Game.Instance.LevelManager.ReloadScene();
        CurrentState = CharacterState.Respawn;
    }

    private void LockControls(bool locked)
    {
        controlsLocked = locked;
    }

    private void DisableControls()
    {
        controlsLocked = true;
        CurrentState = CharacterState.Idle;
    }

    private void EnableControls()
    {
        controlsLocked = false;
    }

    private void SetPlayerOnLevelLoad()
    {
        characterValues.ResetCharacterValues();

        LevelData levelData = Game.Instance.LevelManager.CurrentLevelData;
        if (levelData != null)
        {
            Vector3 startPosition = Game.Instance.LevelManager.CurrentLevelData.CharacterSpawnPoint.position;
            transform.position = startPosition;
            playerAgent.MoveToTarget(startPosition);
        }       

        StartCoroutine(WaitRespawnTime());
    }

    private IEnumerator WaitRespawnTime()
    {        
        yield return new WaitForSecondsRealtime(respawnTime);  
        EnableControls();
    }

    private void OnDestroy()
    {
        UnRegisterPlayerEvents();
    }

    public void EngagePlayer(Transform enemyTransform)
    {
        transform.LookAt(enemyTransform);
    }
}

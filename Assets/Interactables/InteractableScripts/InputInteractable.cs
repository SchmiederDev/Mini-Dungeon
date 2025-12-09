using System;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class InputInteractable : MonoBehaviour
{
    [SerializeField]
    protected Transform playerTransform;

    [SerializeField]
    private float interactionRadius = 2.5f;

    [SerializeField]
    private Color debugColor = Color.green;

    [SerializeField]
    private string soundEffectName;

    public static Action OnPlayerEnteredInteractableTrigger;
    public static Action OnPlayerExitInteractableTrigger;

    protected virtual void Awake()
    {
        if (playerTransform == null) 
        {
            playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
            if (playerTransform != null)
            {
                Player.OnInteractionActionPerformed += OnPlayerInteraction;
            }
        }
    }

    private void Start()
    {
        SphereCollider collider = GetComponent<SphereCollider>();
        collider.radius = interactionRadius;
        collider.isTrigger = true;
    }

    private void OnPlayerInteraction()
    {
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        if (distance <= interactionRadius)
        {
            Interact();
        }
    }

    protected virtual void Interact()
    {
        //Debug.Log($"Player interacted with: {gameObject.name}");
        PlayInteractionSound();
    }

    private void PlayInteractionSound()
    {
        if (!string.IsNullOrEmpty(soundEffectName))
        {
            Game.Instance.AudioManager.PlayEffect(soundEffectName);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player"))
        {
            return;
        }

        OnPlayerEnteredInteractableTrigger?.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag("Player"))
        {
            return;
        }

        OnPlayerExitInteractableTrigger?.Invoke();
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = debugColor;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }

    private void OnValidate()
    {
        GetComponent<SphereCollider>().radius = interactionRadius;
    }

    private void OnDisable()
    {
        Player.OnInteractionActionPerformed -= OnPlayerInteraction;
    }

}

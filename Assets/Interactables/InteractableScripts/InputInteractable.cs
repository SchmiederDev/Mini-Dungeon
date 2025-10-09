using UnityEngine;

public class InputInteractable : MonoBehaviour
{
    [SerializeField]
    protected Transform playerTransform;

    [SerializeField]
    private float interactionRadius = 1.5f;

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
    }

    private void OnDisable()
    {
        Player.OnInteractionActionPerformed -= OnPlayerInteraction;
    }

}

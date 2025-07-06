using UnityEngine;

public class InputInteractable : MonoBehaviour
{
    [SerializeField]
    private Transform playerTransform;

    [SerializeField]
    private float interactionRadius = 1.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerTransform != null) 
        {
            Player.OnInteractionActionPerformed += OnPlayerInteraction;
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
        Debug.Log($"Player interacted with: {gameObject.name}");
    }

    private void OnDisable()
    {
        Player.OnInteractionActionPerformed -= OnPlayerInteraction;
    }

}

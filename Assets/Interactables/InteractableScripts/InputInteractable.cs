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

    protected virtual void Start()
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

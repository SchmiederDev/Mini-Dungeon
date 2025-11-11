using UnityEngine;

[RequireComponent (typeof(BoxCollider))]
public class BoxTrigger : MonoBehaviour
{
    [SerializeField]
    private string triggerObjectTag;

    [SerializeField]
    private Color debugColor = Color.magenta;

    private void Start()
    {
        Collider collider = GetComponent<Collider>();
        collider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(triggerObjectTag))
        {
            return;
        }

        Interact(other.gameObject);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag(triggerObjectTag))
        {
            return;
        }

        OnInteractionEnded();
    }

    private void OnDrawGizmosSelected()
    {
        BoxCollider boxCollider = GetComponent<BoxCollider>();
        Gizmos.color = debugColor;
        Gizmos.DrawCube(transform.position, boxCollider.size);
    }


    protected virtual void Interact(GameObject triggeringObject) { }

    protected virtual void OnInteractionEnded() { } 

}

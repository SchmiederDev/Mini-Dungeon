using UnityEngine;

[RequireComponent (typeof(BoxCollider))]
public class LevelTransition : MonoBehaviour
{   

    [SerializeField]
    private string nextLevelName;

    [SerializeField]
    private Color GizmoColor = Color.green;

    private void Awake()
    {
        Collider collider = GetComponent<Collider>();
        collider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
        { 
            return; 
        }

        if (!Game.Instance.LevelManager.LevelLoading)
        {
            Game.Instance.LevelManager.LoadLevel(nextLevelName);
        }
    }

    private void OnDrawGizmos()
    {
        BoxCollider collider = GetComponent<BoxCollider>();
        Gizmos.color = GizmoColor;
        Gizmos.DrawCube(transform.position + collider.center, collider.size);
    }
}

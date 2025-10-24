using UnityEngine;

public class EnemySpawnPoint : MonoBehaviour
{
    [SerializeField]
    private Color gizmoColor = Color.red;

    [SerializeField]
    private float debugDrawRadius = 2.5f;

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawSphere(transform.position, debugDrawRadius);
    }
}

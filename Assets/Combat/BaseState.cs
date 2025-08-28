using UnityEngine;
using UnityEngine.AI;

public class BaseState : MonoBehaviour
{
    [SerializeField]
    protected NavMeshAgent agent;

    [SerializeField]
    protected EnemyStats stats;

    [SerializeField]
    protected Animator animator;

    protected virtual void Awake()
    {
        if (stats == null)
        {
            stats = GetComponent<EnemyStats>();
        }

        if (agent == null)
        {
            agent = GetComponent<NavMeshAgent>();
        }

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }
}

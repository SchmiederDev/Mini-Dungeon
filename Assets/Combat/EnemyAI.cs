using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [SerializeField]
    private Player player;

    [SerializeField]
    private EnemyStats stats;

    void Awake()
    {
        if (player == null) 
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        }

        if (stats == null)
        {
            stats = GetComponent<EnemyStats>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

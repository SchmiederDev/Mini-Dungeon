using UnityEngine;

public class SpellStaff : MonoBehaviour
{
    [SerializeField, Range(0, 100)]
    private int staffDamage = 1;

    [SerializeField]
    private Player player;

    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {        
        if (other.CompareTag("Enemy")) 
        {
            EnemyStats enemyStats = other.gameObject.GetComponent<EnemyStats>();
            if (enemyStats != null && player.CurrentState == CharacterState.Attack) 
            {
                enemyStats.TakeDamage(staffDamage);
            }
        }
    }
}

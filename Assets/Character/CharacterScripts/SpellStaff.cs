using System.Collections;
using UnityEngine;

public class SpellStaff : MonoBehaviour
{
    [SerializeField, Range(0, 100)]
    private int staffDamage = 1;

    [SerializeField]
    private Player player;

    [SerializeField]
    private Transform sourcePoint;

    public bool IsSpellActiveOnStaff { get; private set; } = false;

    private SpellArchetype activeSpell;
    public SpellArchetype ActiveSpell => activeSpell;

    [SerializeField]
    private SpellDataBase spellDB;

    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        }
    }

    public void ActivateSpellOnStaff(SpellArchetype archetype)
    {
        if (archetype != null)
        {
            Debug.Log("activate called");
            IsSpellActiveOnStaff = true;
            activeSpell = archetype;
            GameObject prefab = spellDB.FindPrefab(activeSpell.SpellName);
            if (prefab != null) 
            {
                Debug.Log("found spell");

                GameObject instance = Instantiate(prefab, sourcePoint.position, Quaternion.identity);
                instance.transform.parent = transform;
                StartCoroutine(DeactivateSpell(instance));
            }
        }
    }

    private IEnumerator DeactivateSpell(GameObject instance)
    { 
        yield return new WaitForSecondsRealtime(activeSpell.Duration);
        IsSpellActiveOnStaff = false;
        activeSpell = null;
        Destroy(instance);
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

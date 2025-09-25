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

    private SpellObject spellObject;

    [SerializeField]
    private SpellDataBase spellDB;

    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        }

        spellObject = GetComponent<SpellObject>();
    }

    public void ActivateSpellOnStaff(SpellArchetype archetype)
    {
        if (archetype != null)
        {
            IsSpellActiveOnStaff = true;
            activeSpell = archetype;
            spellObject.SetActiveSpell(activeSpell);

            GameObject prefab = spellDB.FindPrefab(activeSpell.SpellName);
            if (prefab != null) 
            {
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
        spellObject.ResetSpell();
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

        if (other.gameObject.CompareTag("SpellTarget"))
        {
            SpellTriggeredMechanism mechanism = other.gameObject.GetComponent<SpellTriggeredMechanism>();
            if (mechanism != null && player.CurrentState == CharacterState.Attack)
            {
                mechanism.ActivateMechanism();
            }
        }

    }
}

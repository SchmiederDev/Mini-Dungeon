using System.Collections;
using UnityEngine;

public class SpellStaff : MonoBehaviour
{
    [SerializeField, Range(0, 100)]
    private int staffDamage = 1;

    private int currentDamage;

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
        currentDamage = staffDamage;
    }

    public void ActivateSpellOnStaff(SpellArchetype archetype)
    {
        if (archetype != null)
        {
            IsSpellActiveOnStaff = true;
            activeSpell = archetype;
            spellObject.SetActiveSpell(activeSpell);
            currentDamage = staffDamage + activeSpell.EffectValue;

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
        currentDamage = staffDamage;
        spellObject.ResetSpell();
        Destroy(instance);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            EnemyStats enemyStats = other.gameObject.GetComponent<EnemyStats>();
            if (enemyStats != null && player.CurrentState == CharacterState.Attack)
            {
                if (IsSpellActiveOnStaff) 
                {
                    enemyStats.TakeDamage(currentDamage, false, activeSpell.SourceType);
                }
                else
                {
                    enemyStats.TakeDamage(currentDamage, true, SourceType.None);
                }
                return;
            }
        }

        if (other.gameObject.CompareTag("SpellTarget") && player.CurrentState == CharacterState.Attack)
        {
            SpellTarget target = other.gameObject.GetComponent<SpellTarget>();
            if (target != null) 
            {
                if (target is SpellDestructible) 
                {
                    if (target is SourceTypeDestructible && IsSpellActiveOnStaff)
                    {
                        (target as SourceTypeDestructible).TakeDamage(currentDamage, 1f, activeSpell.SourceType);
                        return;
                    }

                    (target as SpellDestructible).TakeDamage(currentDamage, 1f);
                }

                else 
                {
                    target.TriggerSpellAction(activeSpell);
                }
            }
        }

    }
}

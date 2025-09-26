using UnityEngine;

public class SpellProjectile : MonoBehaviour
{
    [SerializeField]
    private float projectileSpeed = 5f;

    private Transform target;

    private Vector3 direction;

    private Collider projectileCollider;

    private bool wasInitialized = false;

    private SpellArchetype sourceSpell;

    public void InitProjectile(Transform target, Transform source, Transform character, SpellArchetype spell)
    {
        this.target = target;
        this.sourceSpell = spell;
        
        projectileCollider = GetComponent<Collider>();
        if (!projectileCollider.isTrigger) 
        { 
            projectileCollider.isTrigger = true;
        }

        wasInitialized = true;

        direction = target.position - character.position;
        direction.Normalize();
    }

    private void Update()
    {
        if (wasInitialized) 
        {
            //var step = projectileSpeed * Time.deltaTime;
            //transform.position = Vector3.MoveTowards(transform.position, target.position, step);
            transform.Translate(direction * projectileSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player"))
        {           
            
            if (other.gameObject.CompareTag("SpellTarget") || other.gameObject.CompareTag("Enemy"))
            {
                SpellTarget spellTarget = other.gameObject.GetComponent<SpellTarget>();
                if (spellTarget != null) 
                {
                    spellTarget.TriggerSpellAction(sourceSpell);
                }
            }

            Destroy(gameObject);
        }
    }
}

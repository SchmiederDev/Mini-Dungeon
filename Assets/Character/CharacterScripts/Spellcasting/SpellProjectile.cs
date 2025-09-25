using UnityEngine;

public class SpellProjectile : MonoBehaviour
{
    [SerializeField]
    private float projectileSpeed = 5f;

    private Transform target;

    private Vector3 direction;

    private Collider projectileCollider;

    private bool wasInitialized = false;

    private int damage;

    public void InitProjectile(Transform target, Transform source, Transform character, int damage)
    {
        this.target = target;
        this.damage = damage;
        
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
            if (other.gameObject.CompareTag("Enemy"))
            {
                EnemyStats enemyStats = other.gameObject.GetComponent<EnemyStats>();
                enemyStats.TakeDamage(damage);
            }
            
            if (other.gameObject.CompareTag("SpellTarget"))
            {
                SpellTriggeredMechanism mechanism = target.GetComponent<SpellTriggeredMechanism>();
                if (mechanism != null)
                {
                    mechanism.ActivateMechanism();
                }

                //SpellDestructible destructible = target.GetComponent<SpellDestructible>();
                //if (destructible != null)
                //{
                //    destructible.TakeDamage(damage, Spell.Duration);
                //}
            }

            Destroy(gameObject);
        }
    }
}

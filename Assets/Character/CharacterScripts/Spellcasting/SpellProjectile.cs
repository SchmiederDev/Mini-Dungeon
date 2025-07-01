using UnityEngine;

public class SpellProjectile : MonoBehaviour
{
    [SerializeField]
    private float projectileSpeed = 5f;

    private Transform source;
    private Transform target;

    private Collider projectileCollider;

    private bool wasInitialized = false;

    public void InitProjectile(Transform target, Transform source)
    {
        this.source = source;
        this.target = target;
        transform.position = source.position;
        projectileCollider = GetComponent<Collider>();
        if (!projectileCollider.isTrigger) 
        { 
            projectileCollider.isTrigger = true;
        }

        wasInitialized = true;
    }

    private void Update()
    {
        if (wasInitialized) 
        {
            var step = projectileSpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, target.position, step);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}

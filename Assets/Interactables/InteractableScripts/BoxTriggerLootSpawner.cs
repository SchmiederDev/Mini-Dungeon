using UnityEngine;

public class BoxTriggerLootSpawner : BoxTrigger
{
    [SerializeField]    
    private GameObject lootObject;

    [SerializeField]
    private string spawnAnimationName;

    [SerializeField]
    private bool spawnOnlyOnce = true;

    private bool hasSpawned = false;
    private bool canSpawn = true;

    [SerializeField]
    private Transform spawnPoint;

    private void Awake()
    {
        if (lootObject  == null)
        {
            Debug.LogWarning($"WARNING! No loot prefab provided on {gameObject.name}. Script will self destruct");
            Destroy(this);
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning($"WARNING! No spawn point provided on {gameObject.name}. Script will self destruct");
            Destroy(this);
        }
    }

    protected override void Interact(GameObject triggeringObject)
    {
        base.Interact(triggeringObject);
        if (spawnOnlyOnce)
        {
            if (!hasSpawned)
            {
                SpawnLootObject();
            }
        }

        else
        {
            SpawnLootObject();
        }

    }

    private void SpawnLootObject()
    {
        if (canSpawn)
        {
            GameObject spawnedLoot = Instantiate(lootObject, spawnPoint.position, Quaternion.identity, transform);
            Animator animator = spawnedLoot.GetComponent<Animator>();
            if (animator != null)
            {
                animator.Play(spawnAnimationName);
            }
            hasSpawned = true;
            canSpawn = false;
        }
    }

    protected override void OnInteractionEnded()
    {
        base.OnInteractionEnded();
        canSpawn = true;
    }
}

using System;
using UnityEngine;

public class SpawnLootOnEnemyDeath : MonoBehaviour
{
    [SerializeField]
    private EnemySpawner spawner;

    [SerializeField]
    private string spawnAnimationName;

    [SerializeField]
    private GameObject lootPrefab;

    [SerializeField]
    private AudioSource lootAudio;

    private void Awake()
    {
        if (spawner == null)
        {
            Debug.LogWarning($"WARNING! No enemy spawner assigned on {gameObject.name}. {nameof(EnemyMechanismTrigger)} will self destruct.");
            Destroy(this);
            return;
        }

        spawner.OnAllEnmiesDied += SpawnLoot;
    }

    private void SpawnLoot()
    {
        GameObject loot = Instantiate(lootPrefab, transform.position, Quaternion.identity);
        if (!string.IsNullOrWhiteSpace(spawnAnimationName)) 
        {
            Animator animator = loot.GetComponent<Animator>();
            if (animator == null)
            {
                animator = loot.GetComponentInChildren<Animator>();
            }

            if (animator != null)
            {
                animator.Play(spawnAnimationName);
                Game.Instance.AudioManager.PlayEffect("TreasureBig");
            }
        }
    }
}

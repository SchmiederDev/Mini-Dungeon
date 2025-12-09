using UnityEngine;

public class EnemySounds : MonoBehaviour
{
    [SerializeField]
    private EnemyAI enemyAI;

    [SerializeField]
    private Sound idleSound;

    [SerializeField]
    private Sound patrolSound;

    [SerializeField]
    private Sound chaseSound;

    [SerializeField]
    private Sound attackSound;

    [SerializeField]
    private Sound hitSound;

    [SerializeField]
    private Sound dyingSound;

    private Sound currentStateSound;

    private EnemyAIState currentEnemyState;

    private void Awake()
    {
        if (enemyAI == null) 
        {
            enemyAI = GetComponent<EnemyAI>();
        }

        currentEnemyState = enemyAI.CurrentAIState;
        InitEnemySounds();
    }

    private void InitEnemySounds()
    {
        InitSound(idleSound);
        InitSound(patrolSound);
        InitSound(chaseSound);
        InitSound(attackSound);
        InitSound(hitSound);
        InitSound(dyingSound);
    }

    private void InitSound(Sound sound)
    {
        sound.source = gameObject.AddComponent<AudioSource>();

        sound.source.clip = sound.clip;
        sound.source.volume = sound.volume;
        sound.source.pitch = sound.pitch;
        sound.source.playOnAwake = sound.playOnAwake;
        sound.source.loop = sound.loop;

    }

    private void PlayEnemySoundOnStateChanged(EnemyAIState state)
    {
        if (currentEnemyState != state)
        {
            currentEnemyState = state;
            switch(currentEnemyState) 
            {
                case EnemyAIState.Idle:
                    PlayEnemySound(idleSound);
                    break;
                case EnemyAIState.Patrol:
                    PlayEnemySound(patrolSound);
                    break;
                case EnemyAIState.Chase:
                    PlayEnemySound(chaseSound);
                    break;
                case EnemyAIState.Attack:
                    PlayEnemySound(attackSound);
                    break;
                case EnemyAIState.Hit:
                    PlayEnemySound(hitSound);
                    break;
                case EnemyAIState.Dying:
                    PlayEnemySound(dyingSound);
                    break;
                case EnemyAIState.None:
                default:
                    break;
            }
        }
    }

    private void PlayEnemySound(Sound sound)
    {
        if (sound.source != null)
        {
            if (currentStateSound != null)
            {
                currentStateSound.source.Stop();
            }

            sound.source.Play();
            currentStateSound = sound;
        }
    }

    private void OnEnable()
    {
        enemyAI.OnEnemyStateChanged += PlayEnemySoundOnStateChanged;
    }

    private void OnDisable()
    {
        enemyAI.OnEnemyStateChanged += PlayEnemySoundOnStateChanged;
    }
}

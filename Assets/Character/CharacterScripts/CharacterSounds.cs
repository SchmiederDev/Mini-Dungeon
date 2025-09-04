using UnityEngine;

public class CharacterSounds : MonoBehaviour
{
    [SerializeField]
    private Player player;

    [SerializeField]
    private SpellCastHandler spellCastHandler;

    [SerializeField]
    private Sound idleSound;

    [SerializeField]
    private Sound walkingSound;

    [SerializeField]
    private Sound runningSound;

    [SerializeField]
    private Sound hitSound;

    [SerializeField]
    private Sound dyingSound;

    [SerializeField]
    private Sound respawnSound;

    [SerializeField]
    private AudioSource spellSoundSource;

    private Sound currentStateSound;

    private CharacterState currentState;
    

    private void Awake()
    {
        AssureSpellSoundSource();
        InitCharacterSounds();
        AssurePlayerComponentAndSetDefaultState();
    }

    private void AssureSpellSoundSource()
    {
        if (spellSoundSource == null)
        {
            spellSoundSource = GetComponent<AudioSource>();
        }
    }

    private void AssurePlayerComponentAndSetDefaultState()
    {
        if (player == null)
        {
            player = GetComponentInParent<Player>();
        }
        currentState = player.CurrentState;
    }

    private void InitCharacterSounds()
    {
        InitSound(idleSound);
        InitSound(walkingSound);
        InitSound(runningSound);
        InitSound(hitSound);
        InitSound(dyingSound);
        InitSound(respawnSound);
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

    private void InitSpellSound(Sound sound)
    {
        sound.source = spellSoundSource;
        sound.source.clip = sound.clip;
        sound.source.volume = sound.volume;
        sound.source.pitch = sound.pitch;
        sound.source.playOnAwake = sound.playOnAwake;
        sound.source.loop = sound.loop;
    }

    private void PlaySoundOnStateChanged(CharacterState state)
    {
        if (state != currentState) 
        {
            currentState = state;
            switch (currentState)
            {
                case CharacterState.Idle:
                    PlayCharacterSound(idleSound);
                    break;
                case CharacterState.Walk:
                    PlayCharacterSound(walkingSound);
                    break;
                case CharacterState.Run:
                    PlayCharacterSound(runningSound);
                    break;
                case CharacterState.Cast:
                    InitSpellSound(spellCastHandler.CurrentSpell.Archetype.SpellSound);
                    spellSoundSource.Play();
                    break;
                case CharacterState.Hit:
                    PlayCharacterSound(hitSound);
                    break;
                case CharacterState.Dying:
                    PlayCharacterSound(dyingSound);
                    break;
                case CharacterState.Respawn:
                    PlayCharacterSound(respawnSound);
                    break;
                default:
                    break;
            }
        }
    }

    private void PlayCharacterSound(Sound sound)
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
        player.characterStateChanged += PlaySoundOnStateChanged;
    }

    private void OnDisable()
    {
        player.characterStateChanged -= PlaySoundOnStateChanged;
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioTitleManager : MonoBehaviour
{
    [SerializeField]
    private string mainTitle;

    [SerializeField]
    private List<Sound> gameMusic;

    [SerializeField]
    private List<Sound> soundEffects;

    void Awake()
    {
        InitAudioTitles();
        InitSoundEffects();
        PlayMainTitle();
    }

    private void InitAudioTitles()
    {
        foreach (Sound sound in gameMusic)
        {
            sound.source = gameObject.AddComponent<AudioSource>();

            sound.source.clip = sound.clip;
            sound.source.volume = sound.volume;
            sound.source.pitch = sound.pitch;
            sound.source.playOnAwake = sound.playOnAwake;
            sound.source.loop = sound.loop;
        }
    }

    private void InitSoundEffects()
    {
        foreach (Sound sound in soundEffects)
        {
            sound.source = gameObject.AddComponent<AudioSource>();

            sound.source.clip = sound.clip;
            sound.source.volume = sound.volume;
            sound.source.pitch = sound.pitch;
            sound.source.playOnAwake = sound.playOnAwake;
            sound.source.loop = sound.loop;
        }
    }

    private void PlayMainTitle()
    {
        if (!string.IsNullOrEmpty(mainTitle)) 
        {
            PlayTitle(mainTitle);
        }
    }

    public void PlayTitle(string name)
    {
        Sound SoundToPlay = gameMusic.Find(SoundElement => SoundElement.name == name);

        if (SoundToPlay != null)
        {
            SoundToPlay.source.Play();
        }

        else
        {
            Debug.LogWarning("Title " + name + " not found");
        }
    }

    public void PlayEffect(string name)
    {
        Sound SoundToPlay = soundEffects.Find(SoundElement => SoundElement.name == name);

        if (SoundToPlay != null)
        {
            //if (!SoundToPlay.source.isPlaying && SoundToPlay.canPlay)
            //{
            //    SoundToPlay.source.Play();
            //    SoundToPlay.canPlay = false;
            //    ResetSoundOnPlay(SoundToPlay.source.clip.length, SoundToPlay);
            //}

            if (!SoundToPlay.source.isPlaying)
            {
                SoundToPlay.source.Play();
            }
        }

        else
        {
            Debug.LogWarning("Sound Effect " + name + " not found");
        }
    }

    private IEnumerator ResetSoundOnPlay(float clipLength, Sound soundPlaying)
    {
        yield return new WaitForSeconds(clipLength);
        soundPlaying.canPlay = true;
    }
}

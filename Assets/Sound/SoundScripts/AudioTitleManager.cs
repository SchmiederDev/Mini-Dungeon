using System.Collections.Generic;
using UnityEngine;

public class AudioTitleManager : MonoBehaviour
{
    [SerializeField]
    private string mainTitle;

    [SerializeField]
    private List<Sound> gameMusic;

    void Awake()
    {
        InitAudioTitles();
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
}

using System;
using UnityEngine;
using UnityEngine.Audio;

[Serializable]
public class Sound
{
    public AudioClip clip;

    [HideInInspector]
    public AudioSource source;

    public string name;

    [Range(0f, 1f)]
    public float volume;

    [Range(-1f, 3f)]
    public float pitch;

    public bool playOnAwake;

    public bool loop;

    public bool canPlay = true;

}

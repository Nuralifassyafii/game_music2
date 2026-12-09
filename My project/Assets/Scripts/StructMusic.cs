using UnityEngine;

public struct StructMusic
{
    public AudioSource audioSource { get; private set; }
    public AudioClip audioClip { get; private set; }

    public StructMusic(AudioSource audioSource, AudioClip audioClip)
    {
        this.audioSource = audioSource;
        this.audioClip = audioClip;
        
    }
}

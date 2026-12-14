using System;
using UnityEngine;

public struct StructMusic
{
    public Boolean isPlaying { get; private set; }

    public StructMusic(Boolean isPlayed)
    {
        this.isPlaying = isPlayed;
    }
}

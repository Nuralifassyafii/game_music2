using UnityEngine;

public struct StructStatePlayed
{
    public EnumState state { get; private set;}

    public StructStatePlayed(EnumState state)
    {
        this.state = state;
    }
}

using System;
using UnityEngine;

public class WorldSystemManager : MonoBehaviour
{
    private Boolean isMoving = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SetIsMoving(Boolean moving)
    {
        isMoving = moving;
    }

    public Boolean GetIsMoving()
    {
        return isMoving;
    }
}

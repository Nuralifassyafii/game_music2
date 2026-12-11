using UnityEngine;

public class StateManager : MonoBehaviour
{
    private EnumState currentState = EnumState.moving;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameContext.SceneEvents.Subscribe<StructStatePlayed>(ChangeState);
    }

    private void OnDisable()
    {
        GameContext.SceneEvents?.Unsubscribe<StructStatePlayed>(ChangeState);
    }

    public void ChangeState(StructStatePlayed evt)
    {
        currentState = evt.state;
    }

    public EnumState GetCurrentState()
    {
        return currentState;
    }

    public void SetState(EnumState toState)
    {
        currentState = toState;
    }
}


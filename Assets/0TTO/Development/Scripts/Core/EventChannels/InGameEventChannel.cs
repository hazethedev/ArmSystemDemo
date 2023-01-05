using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event Channels/In Game Event Channel")]
public class InGameEventChannel : ScriptableObject
{
    public UnityAction GameStartedEvent;
    public UnityAction LevelStartedEvent;
    public UnityAction LevelAccomplishedEvent;
    public UnityAction LevelFailedEvent;
    public UnityAction<GameStateChangedEventArgs> GameStateChangedEvent;

    public UnityAction<int> MoneyUpdatedEvent;

    public void RaiseGameStartedEvent() => GameStartedEvent?.Invoke();
    public void RaiseLevelStartedEvent() => LevelStartedEvent?.Invoke();
    public void RaiseLevelAccomplishedEvent() => LevelAccomplishedEvent?.Invoke();
    public void RaiseLevelFailedEvent() => LevelFailedEvent?.Invoke();
    public void RaiseGameStateChangedEvent(GameStateChangedEventArgs eventArgs) => GameStateChangedEvent?.Invoke(eventArgs);

    public void RaiseMoneyUpdatedEvent(int updateAmount) => MoneyUpdatedEvent?.Invoke(updateAmount);
}

public class GameStateChangedEventArgs
{
    public GameState PreviousState { get; }
    public GameState CurrentState { get; }

    public GameStateChangedEventArgs(GameState from, GameState to)
    {
        PreviousState = from;
        CurrentState = to;
    }
}
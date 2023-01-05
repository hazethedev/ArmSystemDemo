using UnityEngine;

namespace Serazz.Utility
{
    public abstract class StatefulMono<TState, TStateChangedEventArgs> : MonoBehaviour where TState : struct, System.Enum
    {
        // first parameter represents previous state
        // second parameter represents current state
        public System.Action<TState, TState> StateChangedEvent;

        [field: SerializeField] public TState State { get; protected set; }

        protected void ChangeState(TState stateToChange, bool forceToChange = false)
        {
            if (State.Equals(stateToChange) && !forceToChange) return;

            TState previousState = State;
            State = stateToChange;
            StateChangedEvent?.Invoke(previousState, State);
        }
    }
}
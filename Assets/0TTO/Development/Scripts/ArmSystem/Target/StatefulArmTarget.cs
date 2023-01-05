using System;
using UnityEngine;

namespace Serazz.ArmSystem
{
    public class StatefulArmTarget<TState> : ArmTarget where TState : struct, Enum
    {
        // first parameter represents previous state
        // second parameter represents current state
        public Action<TState, TState> StateChangedEvent;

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

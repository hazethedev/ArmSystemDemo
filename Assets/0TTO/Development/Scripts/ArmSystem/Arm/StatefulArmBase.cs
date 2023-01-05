using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Serazz.ArmSystem
{
    public abstract class StatefulArmBase<TState> : ArmBase where TState : struct, Enum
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

        protected virtual void MoveByPath(TState stateToChange, bool forceToChangeState = false, float duration = -1f, bool isLocalPath = true, params Vector3[] waypoints)
        {
            ChangeState(stateToChange, forceToChangeState);
            base.MoveByPath(duration, isLocalPath, waypoints);
        }
    }
}

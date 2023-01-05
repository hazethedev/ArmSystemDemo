using System;
using UnityEngine;

namespace Serazz.ArmSystem
{
    public class StatefulTargettedArmBase<TState, TTarget, TTargetState> : TargettedArmBase<TTarget>
        where TState : struct, Enum
        where TTarget : StatefulArmTarget<TTargetState>
        where TTargetState : struct, Enum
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

        public override void SetTarget(TTarget target)
        {
            base.SetTarget(target);
            target.StateChangedEvent += OnTargetStateChanged;
        }

        public override void ClearTarget()
        {
            Target.StateChangedEvent -= OnTargetStateChanged;
            base.ClearTarget();
        }

        protected virtual void MoveByPath(TState stateToChange, bool forceToChangeState = false, float duration = -1, bool isLocalPath = true, params Vector3[] waypoints)
        {
            ChangeState(stateToChange, forceToChangeState);
            base.MoveByPath(duration, isLocalPath, waypoints);
        }

        protected virtual void OnTargetStateChanged(TTargetState targetPreviousState, TTargetState targetCurrentState) { }
    }
}

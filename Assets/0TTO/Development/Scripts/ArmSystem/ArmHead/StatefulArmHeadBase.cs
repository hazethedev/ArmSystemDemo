using DG.Tweening;
using System;
using UnityEngine;

namespace Serazz.ArmSystem
{
    public abstract class StatefulArmHeadBase<TState> : ArmHeadBase where TState : struct, Enum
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

        protected Sequence CreateHeadSequence(TState stateToChange, float duration = -1, float timeScale = 1,
            Action onStart = null, Action onStepComplete = null, Action onComplete = null, Action onKill = null, Action onPlay = null, Action onPause = null)
        {
            ChangeState(stateToChange);
            return base.CreateHeadSequence(duration, timeScale, onStart, onStepComplete, onComplete, onKill, onPlay, onPause);
        }
    }
}

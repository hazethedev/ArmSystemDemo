using System;
using DG.Tweening;

namespace Serazz.Utility
{
    public class SequenceCreateEventArgs
    {
        public Sequence Sequence { get; }
        public float Duration { get; set; }
        public Action StartEvent { get; private set; }
        public Action StepCompleteEvent { get; private set; }
        public Action CompleteEvent { get; private set; }
        public Action KillEvent { get; private set; }
        public Action PauseEvent { get; private set; }
        public Action PlayEvent { get; private set; }

        public SequenceCreateEventArgs(Sequence sequence, float duration, float timeScale = 1f)
        {
            Sequence = sequence;
            Duration = duration;

            Sequence.timeScale = timeScale;
        }

        public void OnStart(Action callback) => StartEvent = callback;
        public void OnStepComplete(Action callback) => StepCompleteEvent = callback;
        public void OnComplete(Action callback) => CompleteEvent = callback;
        public void OnKill(Action callback) => KillEvent = callback;
        public void OnPause(Action callback) => PauseEvent = callback;
        public void OnPlay(Action callback) => PlayEvent = callback;
    }
}
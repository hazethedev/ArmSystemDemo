using DG.Tweening;
using UnityEngine;

namespace Serazz.ArmSystem
{
    public class ArmHeadBase : MonoBehaviour
    {
        public System.Action<Utility.SequenceCreateEventArgs> ArmHeadSequenceCreateEvent;
        [field: SerializeField] public float DefaultSequenceDuration { get; protected set; } = 1f;
        protected Sequence m_HeadSequence;

        protected virtual Sequence CreateHeadSequence(float duration = -1f, float timeScale = 1f,
            System.Action onStart = null, System.Action onStepComplete = null, System.Action onComplete = null, System.Action onKill = null, System.Action onPlay = null, System.Action onPause = null)
        {
            BeforeSequenceCreate();

            Utils.KillTweenIfActive(ref m_HeadSequence);
            duration = duration == -1 ? DefaultSequenceDuration : duration;
            m_HeadSequence = DOTween.Sequence();

            Utility.SequenceCreateEventArgs eventArgs = new Utility.SequenceCreateEventArgs(m_HeadSequence, duration, timeScale);
            ArmHeadSequenceCreateEvent += OnSequenceCreate;
            ArmHeadSequenceCreateEvent?.Invoke(eventArgs);
            ArmHeadSequenceCreateEvent -= OnSequenceCreate;

            m_HeadSequence
                .OnStart(() => { onStart?.Invoke(); eventArgs.StartEvent?.Invoke(); })
                .OnStepComplete(() => { onStepComplete?.Invoke(); eventArgs.StepCompleteEvent?.Invoke(); })
                .OnComplete(() => { onComplete?.Invoke(); eventArgs.CompleteEvent?.Invoke(); })
                .OnPause(() => { onPause?.Invoke(); eventArgs.PauseEvent?.Invoke(); })
                .OnPlay(() => { onPlay?.Invoke(); eventArgs.PlayEvent?.Invoke(); })
                .OnKill(() => { onKill?.Invoke(); eventArgs.KillEvent?.Invoke(); });

            return m_HeadSequence;
        }

        protected virtual void BeforeSequenceCreate() { }
        protected virtual void OnSequenceCreate(Utility.SequenceCreateEventArgs eventArgs) { }
    }
}

using DG.Tweening;
using System;
using UnityEngine;

namespace Serazz.ArmSystem
{
    public abstract class ArmBase : MonoBehaviour
    {
        public Action<Utility.SequenceCreateEventArgs> ArmMoveSequenceCreateEvent;

        [SerializeField] protected Transform m_RigTarget;
        [field: SerializeField] public float DefaultSequenceDuration { get; protected set; } = 1f;
        [field: SerializeField] public float DefaultSequenceTimeScale { get; protected set; } = 1f;

        protected Sequence m_ArmMoveSequence;

        protected virtual Tween CreateMoveTween(Transform rigTargetParentTransform, float duration, params Vector3[] waypoints)
            => rigTargetParentTransform.DOPath(waypoints, duration, PathType.CatmullRom);
        protected virtual Tween CreateLocalMoveTween(Transform rigTargetParentTransform, float duration, params Vector3[] waypoints)
            => rigTargetParentTransform.DOLocalPath(waypoints, duration, PathType.CatmullRom);

        protected virtual void MoveByPath(float duration = -1f, bool isLocalPath = true, params Vector3[] waypoints)
        {
            KillTweenIfActive(ref m_ArmMoveSequence);
            duration = duration == -1 ? DefaultSequenceDuration : duration;
            m_ArmMoveSequence = DOTween.Sequence();

            Utility.SequenceCreateEventArgs eventArgs = new Utility.SequenceCreateEventArgs(m_ArmMoveSequence, duration, DefaultSequenceTimeScale);
            ArmMoveSequenceCreateEvent += OnMoveSequenceCreate;
            ArmMoveSequenceCreateEvent?.Invoke(eventArgs);
            ArmMoveSequenceCreateEvent -= OnMoveSequenceCreate;

            Tween pathTween;

            if (isLocalPath) pathTween = CreateLocalMoveTween(m_RigTarget, duration, waypoints);
            else pathTween = CreateMoveTween(m_RigTarget, duration, waypoints);

            m_ArmMoveSequence
                .Join(pathTween)
                .OnStart(() => eventArgs.StartEvent?.Invoke())
                .OnStepComplete(() => eventArgs.StepCompleteEvent?.Invoke())
                .OnComplete(() => eventArgs.CompleteEvent?.Invoke())
                .OnPause(() => eventArgs.PauseEvent?.Invoke())
                .OnPlay(() => eventArgs.PlayEvent?.Invoke())
                .OnKill(() => eventArgs.KillEvent?.Invoke());
        }

        protected virtual void OnMoveSequenceCreate(Utility.SequenceCreateEventArgs eventArgs) { }

        private void KillTweenIfActive<T>(ref T tween, bool nullify = true) where T : Tween
        {
            if (tween != null && tween.IsActive())
            {
                tween.Kill();
                if (nullify) tween = null;
            }
        }
    }
}

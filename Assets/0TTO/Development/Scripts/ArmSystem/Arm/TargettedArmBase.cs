using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Serazz.ArmSystem
{
    public class TargettedArmBase<TTarget> : ArmBase where TTarget : Component
    {
        [field: SerializeField] protected TTarget Target { get; private set; }

        public virtual void SetTarget(TTarget target)
        {
            Target = target;
        }

        public virtual void ClearTarget()
        {
            Target = null;
        }

        public virtual void MoveToTarget(float duration = -1f)
        {
            if (Target)
            {
                Vector3 targetPos = GetTargetPosition(Target.transform.position, false);

                MoveByPath(-1f, false, m_RigTarget.position, targetPos);
            }
            else OnNullTargetAction();

        }

        protected virtual Vector3 GetTargetPosition(Vector3 currentTargetPosition, bool isLocal) => currentTargetPosition;
        protected virtual void OnNullTargetAction() { Debug.LogWarning("MoveToTarget(float duration) invoked without a target."); }
    }
}

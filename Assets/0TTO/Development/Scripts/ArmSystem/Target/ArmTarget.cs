using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Serazz.ArmSystem
{
    public class ArmTarget : MonoBehaviour
    {
        public virtual Vector3 GetTargetPosition(Vector3 offset = default)
        {
            Vector3 targetPos = transform.position;
            targetPos += offset;

            return targetPos;
        }
    }
}

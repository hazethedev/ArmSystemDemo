using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Serazz.ArmSystem;

public class SimpleTarget : StatefulArmTarget<SimpleTargetState>
{
    public void FreeToCollect() => ChangeState(SimpleTargetState.Idle, true);

    public void Collect() => ChangeState(SimpleTargetState.Collected);
    public void Release()
    {
        transform.SetParent(null, true);

        Vector3 gravity = Physics.gravity;
        gravity.y *= 10f;
        Physics.gravity = gravity;

        GetComponent<Rigidbody>().isKinematic = false;

        ChangeState(SimpleTargetState.Released);
    }

    public void ResetTarget()
    {
        ChangeState(SimpleTargetState.None);
    }
}

public enum SimpleTargetState
{
    None,
    Idle,
    Collected,
    Released,
}

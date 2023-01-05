using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Serazz.ArmSystem;

public class SimpleArmController : StatefulTargettedArmBase<SimpleArmControllerState, SimpleTarget, SimpleTargetState>
{
    public Transform Head;

    public Transform InitialRefPoint;
    public Transform ReleaseRefPoint;
    public Transform PathHelperPoint;
    public SimpleTarget TargetToSet;

    [SerializeField] private InGameEventChannel m_InGameEventChannel;

    private void Awake()
    {
        m_InGameEventChannel.LevelStartedEvent += OnLevelStart;
    }

    private void Start()
    {
        SetTarget(TargetToSet);
    }

    private void OnDestroy()
    {
        m_InGameEventChannel.LevelStartedEvent -= OnLevelStart;
    }

    private void OnLevelStart()
    {
        Target.FreeToCollect();
    }


    protected override void OnTargetStateChanged(SimpleTargetState targetPreviousState, SimpleTargetState targetCurrentState)
    {
        switch (targetCurrentState)
        {
            case SimpleTargetState.None:

                Debug.Log("DEMO FINISHED.");

                break;

            case SimpleTargetState.Idle:

                MoveToTarget();

                break;
            case SimpleTargetState.Collected:

                MoveToReleasePoint();

                break;
            case SimpleTargetState.Released:

                MoveInitPosition();

                break;
        }
    }

    protected override void OnMoveSequenceCreate(Serazz.Utility.SequenceCreateEventArgs eventArgs)
    {
        switch (State)
        {
            case SimpleArmControllerState.MovingToTarget:

                eventArgs.OnComplete(() => 
                {
                    Target.transform.SetParent(Head, true);
                    Target.Collect();
                });

                break;

            case SimpleArmControllerState.MovingToReleasePoint:

                eventArgs.OnComplete(() => Target.Release());

                break;

            case SimpleArmControllerState.GoingIdle:

                eventArgs.OnComplete(() =>
                {
                    ChangeState(SimpleArmControllerState.Idle);
                    Target.ResetTarget();
                    ClearTarget();
                });

                break;

        }
    }

    private void MoveToReleasePoint()
    {
        MoveByPath(SimpleArmControllerState.MovingToReleasePoint, false, -1f,
                isLocalPath: true,
                m_RigTarget.localPosition, PathHelperPoint.localPosition, ReleaseRefPoint.localPosition
            );
    }

    private void MoveInitPosition()
    {
        MoveByPath(SimpleArmControllerState.GoingIdle, false, -1f,
                isLocalPath: true,
                m_RigTarget.localPosition, PathHelperPoint.localPosition, InitialRefPoint.localPosition
            );
    }

    public sealed override void MoveToTarget(float duration = -1)
    {
        if (Target)
        {
            ChangeState(SimpleArmControllerState.MovingToTarget);
            base.MoveToTarget(duration);
        }
        else OnNullTargetAction();
    }
    protected override Vector3 GetTargetPosition(Vector3 currentTargetPosition, bool isLocal) => Target.GetTargetPosition(new Vector3(0f, 1.5f, 0f));
}

public enum SimpleArmControllerState
{
    None,
    Idle,
    MovingToTarget,
    CollectBegin,
    CollectEnd,
    MovingToReleasePoint,
    GoingIdle,
}

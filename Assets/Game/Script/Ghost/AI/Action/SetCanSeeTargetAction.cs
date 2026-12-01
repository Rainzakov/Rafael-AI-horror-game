using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set can See Target", story: "Set [CanSeeTarget] from [AI]", category: "Action", id: "e87dbbb10a0a03c68aed0e8ad1016fb9")]
public partial class SetCanSeeTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<bool> CanSeeTarget;
    [SerializeReference] public BlackboardVariable<GhostAIController> AI;

    protected override Status OnStart()
    {
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (AI.Value == null && AI.Value.SightPerception == null)
        {
            return Status.Failure;
        }

        CanSeeTarget.Value = AI.Value.SightPerception.CanseePlayer;
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}


using System;
using Unity.Behavior;
using UnityEngine;
using Action = Unity.Behavior.Action;
using Unity.Properties;

[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Set Last Seen Position From AI", story: "Set [LastSeenPosition] from [AI]", category: "Action", id: "b61bd47ad8efbf72ea7b97ccec68ecca")]
public partial class SetLastSeenPositionFromAiAction : Action
{
    [SerializeReference] public BlackboardVariable<Vector3> LastSeenPosition;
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
        LastSeenPosition.Value = AI.Value.SightPerception.LastSeenPostion;
        return Status.Success;
    }

    protected override void OnEnd()
    {
    }
}


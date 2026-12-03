using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

// Picks a random reachable NavMesh point within Radius of the agent, for wandering.
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Pick Wander Point", story: "Pick [Point] within [Radius] of [Agent]", category: "Lab2", id: "1c7ff9ff2aa44c838bc60b7b39a1d1dc")]
public partial class PickWanderPointAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<float> Radius;
    [SerializeReference] public BlackboardVariable<Vector3> Point;

    protected override Status OnStart()
    {
        if (Agent.Value == null) return Status.Failure;
        Vector3 origin = Agent.Value.transform.position;
        // Start from the closest NavMesh point, so paths work from anywhere (e.g. inside the cottage).
        if (NavMesh.SamplePosition(origin, out NavMeshHit start, 2f, NavMesh.AllAreas)) origin = start.position;
        var path = new NavMeshPath();

        // Try a few random spots; keep the first one the agent can fully reach.
        for (int i = 0; i < 10; i++)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * Radius.Value;
            Vector3 candidate = origin + new Vector3(offset.x, 0f, offset.y);
            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 1f, NavMesh.AllAreas)
                && NavMesh.CalculatePath(origin, hit.position, NavMesh.AllAreas, path)
                && path.status == NavMeshPathStatus.PathComplete)
            {
                Point.Value = hit.position;
                return Status.Success;
            }
        }
        return Status.Failure;
    }
}

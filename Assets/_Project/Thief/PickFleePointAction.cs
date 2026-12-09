using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

// Picks a reachable point away from the police. If the police isn't close, Point stays where the agent is.
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Pick Flee Point", story: "Pick [Point] away from [Police] if within [Distance] of [Agent]", category: "Lab2", id: "90c4cb6e0d7942e8a14bdf76e2869ca0")]
public partial class PickFleePointAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> Distance;
    [SerializeReference] public BlackboardVariable<Vector3> Point;

    protected override Status OnStart()
    {
        if (Agent.Value == null) return Status.Failure;
        Vector3 origin = Agent.Value.transform.position;
        if (NavMesh.SamplePosition(origin, out NavMeshHit start, 2f, NavMesh.AllAreas)) origin = start.position;
        Point.Value = origin;

        if (Police.Value == null) return Status.Success;
        Vector3 police = Police.Value.transform.position;
        if (Vector3.Distance(origin, police) > Distance.Value) return Status.Success;

        // Try 12 directions and keep the reachable spot farthest from the police, so corners lose.
        float best = 0f;
        var path = new NavMeshPath();
        for (int i = 0; i < 12; i++)
        {
            Vector3 dir = Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward;
            Vector3 candidate = origin + dir * Distance.Value * 1.5f;
            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas)) continue;
            if (!NavMesh.CalculatePath(origin, hit.position, NavMesh.AllAreas, path) || path.status != NavMeshPathStatus.PathComplete) continue;

            float distance = Vector3.Distance(hit.position, police);
            if (distance > best) { best = distance; Point.Value = hit.position; }
        }
        return Status.Success;
    }
}

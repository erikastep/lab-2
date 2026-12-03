using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

// Writes the refuge closest to Target (the thief) into GuardRefuge.
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Find Refuge Near Target", story: "Pick refuge nearest to [Target] from [Refuge1] [Refuge2] [Refuge3] into [GuardRefuge]", category: "Lab2", id: "39f114b29ce04414b6bde0f6860fcc87")]
public partial class FindRefugeNearTargetAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<GameObject> Refuge1;
    [SerializeReference] public BlackboardVariable<GameObject> Refuge2;
    [SerializeReference] public BlackboardVariable<GameObject> Refuge3;
    [SerializeReference] public BlackboardVariable<GameObject> GuardRefuge;

    protected override Status OnStart()
    {
        if (Target.Value == null) return Status.Failure;

        GameObject best = null;
        float bestDistance = float.MaxValue;
        foreach (var refuge in new[] { Refuge1.Value, Refuge2.Value, Refuge3.Value })
        {
            if (refuge == null) continue;
            float distance = PathLength(Target.Value.transform.position, refuge.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = refuge;
            }
        }

        if (best == null) return Status.Failure;
        GuardRefuge.Value = best;
        return Status.Success;
    }

    // Walking distance on the NavMesh, so walls count (falls back to straight line).
    static float PathLength(Vector3 from, Vector3 to)
    {
        var path = new NavMeshPath();
        if (!NavMesh.CalculatePath(from, to, NavMesh.AllAreas, path)) return Vector3.Distance(from, to);
        float length = 0f;
        for (int i = 1; i < path.corners.Length; i++) length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
        return length;
    }
}

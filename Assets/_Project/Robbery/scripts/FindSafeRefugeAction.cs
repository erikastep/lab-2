using System;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.AI;
using Unity.Properties;
using Action = Unity.Behavior.Action;

// Picks the refuge with the shortest walking path for the thief,
// skipping refuges the police can reach first. Falls back to the one farthest from the police.
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Find Safe Refuge", story: "[Self] picks a refuge safe from [Police] as [NearestRefuge]", category: "Lab2", id: "5d8c2f7a1b4e4c9aa3f6e0b7d2c41e58")]
public partial class FindSafeRefugeAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<GameObject> Refuge1;
    [SerializeReference] public BlackboardVariable<GameObject> Refuge2;
    [SerializeReference] public BlackboardVariable<GameObject> Refuge3;
    [SerializeReference] public BlackboardVariable<GameObject> NearestRefuge;

    protected override Status OnStart()
    {
        GameObject[] refuges = { Refuge1.Value, Refuge2.Value, Refuge3.Value };
        GameObject best = null, fallback = null;
        float bestDist = float.MaxValue, fallbackDist = -1f;

        foreach (GameObject refuge in refuges)
        {
            if (refuge == null) continue;

            float thiefDist = PathLength(Self.Value.transform.position, refuge.transform.position);
            float policeDist = Police.Value != null
                ? PathLength(Police.Value.transform.position, refuge.transform.position)
                : float.MaxValue;
            if (policeDist > fallbackDist) { fallbackDist = policeDist; fallback = refuge; }

            // Skip refuges the police would reach before the thief
            if (policeDist < thiefDist) continue;

            if (thiefDist < bestDist) { bestDist = thiefDist; best = refuge; }
        }

        NearestRefuge.Value = best != null ? best : fallback;
        return Status.Success;
    }

    // Walking distance along the NavMesh
    private static float PathLength(Vector3 from, Vector3 to)
    {
        NavMeshPath path = new NavMeshPath();
        if (!NavMesh.CalculatePath(from, to, NavMesh.AllAreas, path)) return float.MaxValue;

        float length = 0f;
        for (int i = 1; i < path.corners.Length; i++)
            length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
        return length;
    }
}
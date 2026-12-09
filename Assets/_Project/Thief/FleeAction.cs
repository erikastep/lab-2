using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using UnityEngine.AI;
using Action = Unity.Behavior.Action;

// Runs away while the police is close: keeps heading to the reachable spot farthest from it,
// and finishes once the police is 1.5 x Distance away. Finishes at once if the police isn't close.
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Flee", story: "[Agent] flees from [Police] at [Speed] while within [Distance]", category: "Lab2", id: "6f1d2c8e4b7a4e05a9c3d8e2f0b51c77")]
public partial class FleeAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<float> Distance;
    [SerializeReference] public BlackboardVariable<float> Speed;

    NavMeshAgent agent;
    float nextPick;

    protected override Status OnStart()
    {
        if (Agent.Value == null || Police.Value == null) return Status.Failure;
        agent = Agent.Value.GetComponent<NavMeshAgent>();
        if (agent == null) return Status.Failure;
        if (PoliceDistance() > Distance.Value) return Status.Success;

        agent.speed = Speed.Value;
        PickSpot();
        return Status.Running;
    }

    protected override Status OnUpdate()
    {
        if (PoliceDistance() > Distance.Value * 1.5f) return Status.Success;
        if (Time.time >= nextPick || (!agent.pathPending && agent.remainingDistance < 0.5f)) PickSpot();
        return Status.Running;
    }

    protected override void OnEnd()
    {
        if (agent != null && agent.isOnNavMesh) agent.ResetPath();
    }

    float PoliceDistance() => Vector3.Distance(Agent.Value.transform.position, Police.Value.transform.position);

    // Try 12 directions and go to the reachable spot farthest from the police, so corners lose.
    void PickSpot()
    {
        nextPick = Time.time + 0.5f;
        Vector3 origin = Agent.Value.transform.position, police = Police.Value.transform.position;
        if (NavMesh.SamplePosition(origin, out NavMeshHit start, 2f, NavMesh.AllAreas)) origin = start.position;
        var path = new NavMeshPath();
        float best = -1f;
        Vector3 target = origin;
        for (int i = 0; i < 12; i++)
        {
            Vector3 candidate = origin + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * Distance.Value * 1.5f;
            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 2f, NavMesh.AllAreas)) continue;
            if (!NavMesh.CalculatePath(origin, hit.position, NavMesh.AllAreas, path)) continue;
            if (path.status != NavMeshPathStatus.PathComplete) continue;

            float distance = Vector3.Distance(hit.position, police);
            if (distance > best) { best = distance; target = hit.position; }
        }
        if (best >= 0f) agent.SetDestination(target);
    }
}

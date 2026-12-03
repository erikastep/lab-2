using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

// True when Target is close, in front of Self and not hidden behind a wall or tree.
[Serializable, GeneratePropertyBag]
[Condition(name: "Can See", story: "[Self] can see [Target] within [ViewDistance] and [ViewAngle]", category: "Lab2", id: "7e4e84cb29be46fe8db16d1c9509d857")]
public partial class CanSeeCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> ViewDistance;
    [SerializeReference] public BlackboardVariable<float> ViewAngle;

    public override bool IsTrue()
    {
        return Sees(Self.Value, Target.Value, ViewDistance.Value, ViewAngle.Value);
    }

    public static bool Sees(GameObject selfObject, GameObject targetObject, float viewDistance, float viewAngle)
    {
        if (selfObject == null || targetObject == null) return false;

        Transform self = selfObject.transform;
        Transform target = targetObject.transform;
        Vector3 toTarget = target.position - self.position;
        toTarget.y = 0f;
        if (toTarget.magnitude > viewDistance) return false;
        if (Vector3.Angle(self.forward, toTarget) > viewAngle * 0.5f) return false;

        // Ray at eye height: anything hit before the target blocks the view.
        Vector3 eye = self.position + Vector3.up;
        Vector3 targetEye = target.position + Vector3.up;
        if (Physics.Linecast(eye, targetEye, out RaycastHit hit, ~0, QueryTriggerInteraction.Ignore))
            return hit.transform.IsChildOf(target);
        return true;
    }
}

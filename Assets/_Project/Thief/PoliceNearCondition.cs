using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

// True when the police is within Distance of the target (the treasure), e.g. it came back.
[Serializable, GeneratePropertyBag]
[Condition(name: "Police Near", story: "[Police] is within [Distance] of [Target]", category: "Lab2", id: "3e9d4b1a7c2f4a8e9b6d0c5f1a2e7b34")]
public partial class PoliceNearCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> Distance;

    public override bool IsTrue()
    {
        if (Police.Value == null || Target.Value == null) return false;
        return Vector3.Distance(Police.Value.transform.position, Target.Value.transform.position) <= Distance.Value;
    }
}
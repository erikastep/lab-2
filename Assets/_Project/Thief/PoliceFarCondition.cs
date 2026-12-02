using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

// True when the police is farther than Distance from the target (the treasure).
[Serializable, GeneratePropertyBag]
[Condition(name: "Police Far Away", story: "[Police] is farther than [Distance] from [Target]", category: "Lab2", id: "978b98588a614d72ab840588133438e5")]
public partial class PoliceFarCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Police;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> Distance;

    public override bool IsTrue()
    {
        if (Police.Value == null || Target.Value == null) return false;
        return Vector3.Distance(Police.Value.transform.position, Target.Value.transform.position) > Distance.Value;
    }
}

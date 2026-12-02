using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

// True when the object exists and is active in the scene (e.g. the key wasn't removed).
[Serializable, GeneratePropertyBag]
[Condition(name: "Is Active", story: "[Target] is active", category: "Lab2", id: "7c2e9a41d6b84f03a95e1c7d2b6f8e40")]
public partial class IsActiveCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Target;

    public override bool IsTrue() => Target.Value != null && Target.Value.activeInHierarchy;
}
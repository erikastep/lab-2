using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

// Opposite of Can See: true when Target is out of view (used to stop the chase).
[Serializable, GeneratePropertyBag]
[Condition(name: "Lost Sight", story: "[Self] lost sight of [Target] within [ViewDistance] and [ViewAngle]", category: "Lab2", id: "09f9db958c6b4eb1ab582549abc6799d")]
public partial class LostSightCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Self;
    [SerializeReference] public BlackboardVariable<GameObject> Target;
    [SerializeReference] public BlackboardVariable<float> ViewDistance;
    [SerializeReference] public BlackboardVariable<float> ViewAngle;

    public override bool IsTrue()
    {
        return !CanSeeCondition.Sees(Self.Value, Target.Value, ViewDistance.Value, ViewAngle.Value);
    }
}

using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;
using Action = Unity.Behavior.Action;

// Opens the door: needs a key or a tool. Uses only DoorBlocker, HasKey, HasTool and DoorOpen.
[Serializable, GeneratePropertyBag]
[NodeDescription(name: "Open Door", story: "Open [DoorBlocker] using key [HasKey] or tool [HasTool], set [DoorOpen]", category: "Action/Lab2", id: "b1a2c3d4e5f60718293a4b5c6d7e8f90")]
public partial class OpenDoorAction : Action
{
    [SerializeReference] public BlackboardVariable<GameObject> DoorBlocker;
    [SerializeReference] public BlackboardVariable<bool> HasKey;
    [SerializeReference] public BlackboardVariable<bool> HasTool;
    [SerializeReference] public BlackboardVariable<bool> DoorOpen;

    protected override Status OnStart()
    {
        // Already open: nothing to do.
        if (DoorOpen.Value) return Status.Success;

        // Door missing, or no key and no tool: this route cannot work.
        if (DoorBlocker.Value == null) return Status.Failure;
        if (!HasKey.Value && !HasTool.Value) return Status.Failure;

        // Open it: the NavMeshObstacle goes away with the object, so the path opens up.
        DoorBlocker.Value.SetActive(false);
        DoorOpen.Value = true;
        return Status.Success;
    }
}

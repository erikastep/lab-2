using System;
using Unity.Behavior;
using Unity.Properties;
using UnityEngine;

// Reads a bool (HasKey, HasTool, HasTreasure) from another agent's Blackboard, e.g. the thief.
[Serializable, GeneratePropertyBag]
[Condition(name: "Agent Has Item", story: "[Agent] has [VariableName]", category: "Lab2", id: "dec11034375c44548221a569df2aeee9")]
public partial class AgentHasItemCondition : Condition
{
    [SerializeReference] public BlackboardVariable<GameObject> Agent;
    [SerializeReference] public BlackboardVariable<string> VariableName;

    public override bool IsTrue()
    {
        if (Agent.Value == null) return false;
        var graphAgent = Agent.Value.GetComponent<BehaviorGraphAgent>();
        return graphAgent != null
            && graphAgent.GetVariable(VariableName.Value, out BlackboardVariable<bool> variable)
            && variable.Value;
    }
}

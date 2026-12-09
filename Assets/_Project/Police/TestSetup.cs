using System;
using Unity.Behavior;
using UnityEngine;

// Pick a test case in the Inspector, then press Play.
public class TestSetup : MonoBehaviour
{
    public enum Scenario { Both, Key, ToolOnly, DoorOpen, NoResources }

    public Scenario scenario = Scenario.Both;
    [Tooltip("On: every Play is different. Off: every Play repeats exactly (fixed seed).")]
    public bool randomRuns = true;
    public GameObject key;
    public GameObject tool;
    public GameObject doorBlocker;
    public BehaviorGraphAgent thiefAgent;

    void Awake()
    {
        UnityEngine.Random.InitState(randomRuns ? Environment.TickCount : 12345);
        if (key != null) key.SetActive(scenario == Scenario.Key || scenario == Scenario.Both);
        if (tool != null) tool.SetActive(scenario == Scenario.ToolOnly || scenario == Scenario.Both);
        if (doorBlocker != null) doorBlocker.SetActive(scenario != Scenario.DoorOpen);
    }

    void Start()
    {
        if (thiefAgent != null) thiefAgent.SetVariableValue("DoorOpen", scenario == Scenario.DoorOpen);
    }
}

using Unity.Behavior;

// States of the police FSM (PoliceGraph).
[BlackboardEnum]
public enum PoliceMode
{
    Patrol,
    Chase,
    GuardRefuge
}

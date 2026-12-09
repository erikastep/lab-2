# Gabrielė's part

| Path | What |
|---|---|
| `Assets/_Project/Shared/Models/`, `Materials/` | CC0 models (KayKit, Quaternius) and colours |
| `Assets/_Project/Police/PoliceGraph.asset` | police FSM: Patrol → Chase (sees the thief with the key or tool) → Guard Refuge (guards the refuge nearest the thief for 8 s, then patrols) |
| `Assets/_Project/Police/Nodes/` | Behavior nodes: **Can See**, **Lost Sight**, **Agent Has Item**, **Find Refuge Near Target**, **Stay Hidden** |
| `Assets/_Project/Police/TestSetup.cs` | Inspector dropdown: Both / Key / ToolOnly / DoorOpen / NoResources |
| `Docs/Gabriele/FSM_diagram.png` | FSM diagram for the report |

- DoorBlocker has a NavMeshObstacle with Carve on, so it blocks the path until it is turned off.
- If a test case has no key or no tool, TestSetup turns that object off, so the route check should be "HasKey or Key active" (same for Tool).

**Hiding** (`Thief/HidingGraph`, plug in with Run Subgraph): Find Safe Refuge → Navigate To Target (Target = NearestRefuge, Speed = RunSpeed) → go to Hidden.
**Hidden:** Stay Hidden.

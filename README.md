# Elevator Simulator (Unity)

A multi-elevator simulation built in Unity where floor + direction requests are assigned to the best elevator using a scoring-based dispatcher.

## Project Summary

This project simulates a 4-floor building (`0` to `3`) with multiple elevators.
Users select a floor and a direction (`Up` / `Down`), then the system:

1. evaluates all elevators,
2. picks the best candidate,
3. queues the stop,
4. moves the selected elevator with audio + live status updates.

The project also includes a start scene and a main simulation scene.

## Unity Version

- `6000.3.10f1` (Unity 6)

## Scenes

- `Assets/Scenes/Start-Scene.unity`  
  Entry scene, typically used for navigation/start UI.
- `Assets/Scenes/Main-Scene.unity`  
  Core simulation scene with elevator logic.

Build order is configured in:
- `ProjectSettings/EditorBuildSettings.asset`

## Core Scripts And How They Work

### 1) Request Input Flow

- `FloorButton.cs`  
  Sends selected floor to `FloorSelectionManager`.
- `DirectionButton.cs`  
  Sends selected direction to `FloorSelectionManager`.
- `FloorSelectionManager.cs`  
  Stores selected floor, waits for direction, then calls:
  - `RequestManager.RequestElevator(floor, direction)`

### 2) Elevator Dispatching

- `RequestManager.cs`
  - Holds `List<ElevatorController> elevators`.
  - Finds best elevator using a score:
    - distance penalty (`distance * 2`)
    - queue depth penalty (`queue * 5`)
    - idle bonus (`-3`)
    - direction alignment bonus/penalty
    - reroute penalty if an elevator is already idle on same floor and another idle option exists
  - Sends selected request to:
    - `best.AddRequest(floor, direction)`

### 3) Elevator Movement + Queue

- `ElevatorController.cs`
  - Maintains:
    - current floor
    - movement direction (`Up`, `Down`, `Idle`)
    - request queue (`Queue<int>`)
    - dedupe set (`HashSet<int> pendingFloors`)
  - `AddRequest()` inserts floor into queue with `InsertRequestSmartly()`.
  - `ProcessQueue()` moves elevator stop-by-stop using coroutine.
  - `MoveToFloor()` animates movement using `Vector3.MoveTowards`.
  - Plays movement loop while traveling and ding sound on arrival.
  - Broadcasts global status via event:
    - `ElevatorController.OnGlobalLiftStatusChanged`
  - Has a short cooldown to prevent instant elevator reuse right after stopping.

### 4) UI Status + Button State

- `GlobalLiftStatusUI.cs`  
  Subscribes to elevator global event and updates a TMP text label.
- `LiftUIManager.cs`  
  Enables/disables up/down and floor buttons based on whether all lifts are already at min/max floors.

### 5) Scene Navigation

- `SceneLoaderButton.cs`  
  Loads scene by serialized scene name or by method parameter.

## Architecture (Quick View)

User Input  
`FloorButton` / `DirectionButton`  
-> `FloorSelectionManager`  
-> `RequestManager` (select best lift)  
-> `ElevatorController` (queue + movement + audio + status event)  
-> `GlobalLiftStatusUI` / `LiftUIManager` (UI updates)

## Folder Structure

- `Assets/Scripts/` - Main C# gameplay/system logic
- `Assets/Scenes/` - Unity scenes (`Start-Scene`, `Main-Scene`)
- `Assets/Sound/` - Elevator movement and ding SFX
- `Assets/Settings/` - URP/render settings
- `Packages/` - Unity package dependencies
- `ProjectSettings/` - Unity project configuration

## How To Run

1. Open Unity Hub.
2. Add/open this project folder.
3. Use Unity `6000.3.10f1` (recommended).
4. Open `Assets/Scenes/Start-Scene.unity` or `Assets/Scenes/Main-Scene.unity`.
5. Press Play.

## Customization Guide

### Change number of floors

- Update `floorYPositions` in `ElevatorController.cs`.
- Ensure floor button setup and min/max bounds match in `LiftUIManager.cs`.

### Tune dispatch behavior

- Adjust score weights inside `RequestManager.FindBestElevator()`:
  - distance weight
  - queue penalty
  - direction bonus/penalty
  - reroute penalty

### Change speed or audio

- `speed` in `ElevatorController.cs`
- assign clips:
  - `movementLoopClip`
  - `dingClip`

## Current Limitations

- Dispatch logic is heuristic-based (not full traffic optimization).
- Floor button references in `LiftUIManager` are currently explicit (`floor0Button`, `floor3Button`) and can be generalized for dynamic floor counts.

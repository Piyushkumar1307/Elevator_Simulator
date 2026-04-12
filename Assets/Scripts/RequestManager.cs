using System.Collections.Generic;
using UnityEngine;

public class RequestManager : MonoBehaviour
{
    public List<ElevatorController> elevators;

    public void RequestElevator(int floor, Direction direction)
    {
        Debug.Log($"🟡 REQUEST → Floor: {floor}, Direction: {direction}");

        ElevatorController best = FindBestElevator(floor, direction);

        if (best != null)
        {
            Debug.Log($"🟢 ASSIGNED → {best.gameObject.name} for Floor {floor}");
            best.AddRequest(floor, direction);
        }
        else
        {
            Debug.LogWarning("🔴 ERROR: No elevator found (should NEVER happen)");
        }
    }

    private ElevatorController FindBestElevator(int floor, Direction direction)
    {
        ElevatorController best = null;
        int bestScore = int.MaxValue;
        bool hasAlternativeIdleLift = false;

        foreach (var elevator in elevators)
        {
            if (elevator.IsIdle() && elevator.GetCurrentFloor() != floor)
            {
                hasAlternativeIdleLift = true;
                break;
            }
        }

        foreach (var elevator in elevators)
        {
            int currentFloor = elevator.GetCurrentFloor();
            int distance = Mathf.Abs(currentFloor - floor);
            int queue = elevator.GetQueueDepth();

            int score = 0;

            // 🔥 Base distance
            score += distance * 2;

            // 🔥 Penalize busy lifts (VERY IMPORTANT FIX)
            score += queue * 5;

            // 🔥 Prefer idle lifts
            if (elevator.IsIdle())
            {
                score -= 3;
                Debug.Log($"✅ {elevator.name} is IDLE → bonus");

                // Prefer idle lifts that will approach in call direction.
                // Example: For an UP call at floor 2, prefer cars below floor 2.
                if (direction == Direction.Up && currentFloor > floor)
                {
                    score += 4;
                    Debug.Log($"↕️ {elevator.name} above UP call floor → penalty");
                }
                else if (direction == Direction.Down && currentFloor < floor)
                {
                    score += 4;
                    Debug.Log($"↕️ {elevator.name} below DOWN call floor → penalty");
                }
            }

            // If one lift is already waiting on the same floor, prefer dispatching
            // another idle lift so repeated calls can still move a different car.
            if (hasAlternativeIdleLift && elevator.IsIdle() && currentFloor == floor)
            {
                score += 20;
                Debug.Log($"⛔ {elevator.name} already on Floor {floor} → reroute penalty");
            }

            // 🔥 Direction bonus
            if (!elevator.IsIdle())
            {
                if (elevator.GetDirection() == direction)
                {
                    score -= 2;
                    Debug.Log($"⬆️ {elevator.name} same direction → bonus");
                }
                else
                {
                    score += 3;
                    Debug.Log($"⬇️ {elevator.name} opposite direction → penalty");
                }
            }

            Debug.Log($"📊 {elevator.name} → Distance:{distance}, Queue:{queue}, Score:{score}");

            if (score < bestScore)
            {
                bestScore = score;
                best = elevator;
            }
        }

        Debug.Log($"🏆 FINAL SELECTED → {best.name}");

        return best;
    }
}

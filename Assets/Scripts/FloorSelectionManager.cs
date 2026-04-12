using UnityEngine;

public class FloorSelectionManager : MonoBehaviour
{
    public static FloorSelectionManager Instance;

    private int? selectedFloor = null;
    public RequestManager requestManager;

    private void Awake()
    {
        Instance = this;
    }

    public void SelectFloor(int floor)
    {
        selectedFloor = floor;
        Debug.Log("Selected Floor: " + floor);
    }

    public void SelectDirection(Direction direction)
    {
        if (selectedFloor == null)
        {
            Debug.LogWarning("Select floor first!");
            return;
        }

        requestManager.RequestElevator(selectedFloor.Value, direction);

        // reset after request
        selectedFloor = null;
    }
}
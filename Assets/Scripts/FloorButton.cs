using UnityEngine;

public class FloorButton : MonoBehaviour
{
    public int floor;
    public bool isFloorButton; // NEW

    public void OnPress()
    {
        if (isFloorButton)
        {
            FloorSelectionManager.Instance.SelectFloor(floor);
        }
    }
}
using UnityEngine;

public class DirectionButton : MonoBehaviour
{
    public Direction direction;

    public void OnPress()
    {
        FloorSelectionManager.Instance.SelectDirection(direction);
    }
}
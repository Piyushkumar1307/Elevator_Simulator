using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LiftUIManager : MonoBehaviour
{
    public List<ElevatorController> elevators;

    public Button upButton;
    public Button downButton;

    // 🔥 NEW: Floor buttons
    public Button floor0Button;
    public Button floor3Button;

    private int minFloor = 0;
    private int maxFloor = 3;

    void Update()
    {
        UpdateButtons();
    }

    void UpdateButtons()
    {
        bool allAtMin = true;
        bool allAtMax = true;

        foreach (var lift in elevators)
        {
            if (lift.GetCurrentFloor() != minFloor)
                allAtMin = false;

            if (lift.GetCurrentFloor() != maxFloor)
                allAtMax = false;
        }

        // Direction buttons
        downButton.interactable = !allAtMin;
        upButton.interactable = !allAtMax;

        // 🔥 Floor buttons
        floor0Button.interactable = !allAtMin;
        floor3Button.interactable = !allAtMax;
    }
}
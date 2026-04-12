using TMPro;
using UnityEngine;

public class GlobalLiftStatusUI : MonoBehaviour
{
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private string defaultText = "Waiting for lift request...";

    private void Awake()
    {
        if (statusText == null)
            statusText = GetComponent<TMP_Text>();

        if (statusText != null)
            statusText.text = defaultText;
    }

    private void OnEnable()
    {
        ElevatorController.OnGlobalLiftStatusChanged += HandleStatusChanged;
    }

    private void OnDisable()
    {
        ElevatorController.OnGlobalLiftStatusChanged -= HandleStatusChanged;
    }

    private void HandleStatusChanged(string status)
    {
        if (statusText == null)
            return;

        statusText.text = status;
    }
}


using TMPro;
using UnityEngine;

public class FlashlightUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private FlashlightController flashlightController;
    [SerializeField] private TMP_Text batteryText;

    private void Update()
    {
        if (flashlightController == null || batteryText == null)
        {
            return;
        }

        int batteryPercent = Mathf.RoundToInt(flashlightController.BatteryPercent * 100f);
        batteryText.text = $"Battery: {batteryPercent}%";
    }
}
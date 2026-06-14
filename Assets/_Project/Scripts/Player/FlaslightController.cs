
using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Light flashlightLight;

    [Header("Flashlight Settings")]
    [SerializeField] private KeyCode toggleKey = KeyCode.F;
    [SerializeField] private bool startTurnedOn = true;

    [Header("Battery Settings")]
    [SerializeField] private float maxBattery = 100f;
    [SerializeField] private float batteryDrainRate = 5f;
    [SerializeField] private bool useBattery = true;

    [Header("Flicker Settings")]
    [SerializeField] private bool flickerWhenLowBattery = true;
    [SerializeField] private float lowBatteryThreshold = 20f;
    [SerializeField] private float flickerIntensityMin = 0.5f;
    [SerializeField] private float flickerIntensityMax = 2.2f;
    [SerializeField] private float flickerSpeed = 20f;

    private bool isTurnedOn;
    private float currentBattery;
    private float defaultIntensity;

    public bool IsTurnedOn => isTurnedOn;
    public float CurrentBattery => currentBattery;
    public float BatteryPercent => currentBattery / maxBattery;

    private void Awake()
    {
        if (flashlightLight == null)
        {
            flashlightLight = GetComponent<Light>();
        }

        if (flashlightLight != null)
        {
            defaultIntensity = flashlightLight.intensity;
        }

        currentBattery = maxBattery;
        isTurnedOn = startTurnedOn;

        UpdateLightState();
    }

    private void Update()
    {
        HandleInput();
        HandleBattery();
        HandleLowBatteryFlicker();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleFlashlight();
        }
    }

    private void HandleBattery()
    {
        if (!useBattery)
        {
            return;
        }

        if (!isTurnedOn)
        {
            return;
        }

        if (currentBattery <= 0f)
        {
            currentBattery = 0f;
            isTurnedOn = false;
            UpdateLightState();
            return;
        }

        currentBattery -= batteryDrainRate * Time.deltaTime;
        currentBattery = Mathf.Clamp(currentBattery, 0f, maxBattery);
    }

    private void HandleLowBatteryFlicker()
    {
        if (flashlightLight == null)
        {
            return;
        }

        if (!isTurnedOn)
        {
            return;
        }

        if (!flickerWhenLowBattery)
        {
            flashlightLight.intensity = defaultIntensity;
            return;
        }

        if (currentBattery > lowBatteryThreshold)
        {
            flashlightLight.intensity = defaultIntensity;
            return;
        }

        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f);
        flashlightLight.intensity = Mathf.Lerp(flickerIntensityMin, flickerIntensityMax, noise);
    }

    public void ToggleFlashlight()
    {
        if (useBattery && currentBattery <= 0f)
        {
            isTurnedOn = false;
            UpdateLightState();
            return;
        }

        isTurnedOn = !isTurnedOn;
        UpdateLightState();
    }

    public void AddBattery(float amount)
    {
        currentBattery += amount;
        currentBattery = Mathf.Clamp(currentBattery, 0f, maxBattery);
    }

    public void SetBattery(float amount)
    {
        currentBattery = Mathf.Clamp(amount, 0f, maxBattery);
    }

    private void UpdateLightState()
    {
        if (flashlightLight != null)
        {
            flashlightLight.enabled = isTurnedOn;
        }
    }
}
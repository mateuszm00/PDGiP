using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public class InputDeviceDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text devInfoText; 
    [SerializeField] private TMP_Text instructionText;

    private void Start()
    {
        bool isDev = false;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        isDev = true;
#endif
        devInfoText?.gameObject.SetActive(isDev);
        UpdateDisplay(Keyboard.current);
    }

    private void OnEnable() => InputSystem.onEvent += OnInputEvent;
    private void OnDisable() => InputSystem.onEvent -= OnInputEvent;

    private void OnInputEvent(InputEventPtr eventPtr, InputDevice device)
    {
        if (eventPtr.IsA<StateEvent>() || eventPtr.IsA<DeltaStateEvent>())
            UpdateDisplay(device);
    }

    private void UpdateDisplay(InputDevice device)
    {
        if (device == null) return;

        string devName = "Nieznany";
        string instruction = "Kliknij w 'Klik!', aby zbierać punkty";

        if (device is Keyboard || device is Mouse)
        {
            devName = "Klawiatura + Mysz";
            instruction = "Kliknij myszką w 'Klik!', aby zbierać punkty";
        }
        else if (device is Gamepad gamepad)
        {
            devName = (gamepad.description.product.Contains("Xbox") || gamepad.name.Contains("Xbox")) ? "Pad (Xbox)" : "Kontroler (Pad)";
            instruction = "Kliknij 'A' w 'Klik!', aby zbierać punkty";
        }
        else if (device is Touchscreen)
        {
            devName = "Ekran Dotykowy";
            instruction = "Dotknij palcem w 'Klik!', aby zbierać punkty";
        }

        if (devInfoText != null && devInfoText.gameObject.activeInHierarchy)
            devInfoText.text = $"[DEV] Sterowanie: {devName}";

        if (instructionText != null)
            instructionText.text = instruction;
    }
}

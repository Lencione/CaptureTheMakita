using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    private Light flashlight;
    public bool isOn = false; // Começa desligada

    void Start()
    {
        flashlight = GetComponent<Light>();
        flashlight.enabled = isOn; // Estado inicial
    }

    void Update()
    {
        // Toggle lanterna com tecla F
        if (Input.GetKeyDown(KeyCode.F))
        {
            ToggleFlashlight();
        }
    }

    void ToggleFlashlight()
    {
        isOn = !isOn;
        flashlight.enabled = isOn;

        if (isOn)
        {
            Debug.Log("🔦 Lanterna LIGADA");
        }
        else
        {
            Debug.Log("🔦 Lanterna DESLIGADA");
        }
    }
}
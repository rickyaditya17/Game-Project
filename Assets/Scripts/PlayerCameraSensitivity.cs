using Unity.Cinemachine;
using UnityEngine;

/// <summary>
/// Applies the saved mouse sensitivity multiplier to Cinemachine's player look input.
/// Attach this to the same GameObject as the First Person CinemachineCamera.
/// </summary>
[DisallowMultipleComponent]
public class PlayerCameraSensitivity : MonoBehaviour
{
    [SerializeField] private CinemachineInputAxisController inputAxisController;

    private float[] baseGains;
    private bool captured;

    private void Awake()
    {
        ResolveReferences();
        CaptureBaseGains();
        ApplySensitivity(GameSettings.MouseSensitivity);
    }

    private void OnEnable()
    {
        if (!captured)
        {
            ResolveReferences();
            CaptureBaseGains();
        }

        ApplySensitivity(GameSettings.MouseSensitivity);
    }

    /// <summary>Used by the scene builder to wire the generated hierarchy.</summary>
    public void Bind(CinemachineInputAxisController controller)
    {
        inputAxisController = controller;
        ResolveReferences();
        CaptureBaseGains();
        ApplySensitivity(GameSettings.MouseSensitivity);
    }

    /// <summary>Multiplies the original look gains by the supplied 0.1..5 sensitivity.</summary>
    public void ApplySensitivity(float sensitivity)
    {
        ResolveReferences();
        CaptureBaseGains();

        if (inputAxisController == null || baseGains == null)
        {
            return;
        }

        float multiplier = Mathf.Max(0.01f, sensitivity);
        var controllers = inputAxisController.Controllers;
        int count = Mathf.Min(controllers.Count, baseGains.Length);

        for (int i = 0; i < count; i++)
        {
            var controller = controllers[i];
            controller.Input.Gain = baseGains[i] * multiplier;
        }
    }

    private void ResolveReferences()
    {
        if (inputAxisController == null)
        {
            inputAxisController = GetComponent<CinemachineInputAxisController>();
        }

        if (inputAxisController == null)
        {
            inputAxisController = GetComponentInParent<CinemachineInputAxisController>();
        }
    }

    private void CaptureBaseGains()
    {
        if (captured || inputAxisController == null)
        {
            return;
        }

        var controllers = inputAxisController.Controllers;
        baseGains = new float[controllers.Count];

        for (int i = 0; i < controllers.Count; i++)
        {
            baseGains[i] = controllers[i].Input.Gain;
        }

        captured = true;
    }
}

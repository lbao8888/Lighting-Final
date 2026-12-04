using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SceneLightSwitch : MonoBehaviour
{
    [SerializeField] private Light[] sceneLights;
    [SerializeField, Range(0f, 1f)] private float darkAmbientMultiplier = 0.6f;
    [SerializeField, Range(0f, 1f)] private float darkReflectionMultiplier = 0.65f;
    private readonly List<Light> lightsToRestore = new List<Light>();
    private bool lightsOff;
    private float originalAmbientIntensity;
    private float originalReflectionIntensity;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            ToggleLights();
    }

    private void ToggleLights()
    {
        if (lightsOff)
        {
            RestoreLights();
            return;
        }

        originalAmbientIntensity = RenderSettings.ambientIntensity;
        originalReflectionIntensity = RenderSettings.reflectionIntensity;
        RenderSettings.ambientIntensity = originalAmbientIntensity * darkAmbientMultiplier;
        RenderSettings.reflectionIntensity = originalReflectionIntensity * darkReflectionMultiplier;
        DynamicGI.UpdateEnvironment();

        foreach (Light light in sceneLights)
        {
            if (light == null || light.type == LightType.Directional || !light.enabled || !light.gameObject.activeInHierarchy)
                continue;
            lightsToRestore.Add(light);
            light.enabled = false;
        }
        lightsOff = true;
    }

    private void RestoreLights()
    {
        foreach (Light light in lightsToRestore)
            if (light != null) light.enabled = true;
        lightsToRestore.Clear();
        RenderSettings.ambientIntensity = originalAmbientIntensity;
        RenderSettings.reflectionIntensity = originalReflectionIntensity;
        DynamicGI.UpdateEnvironment();
        lightsOff = false;
    }

    private void OnDisable()
    {
        if (lightsOff) RestoreLights();
    }
}

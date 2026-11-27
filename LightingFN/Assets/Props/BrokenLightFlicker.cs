using System.Collections;
using UnityEngine;

public class BrokenLightFlicker : MonoBehaviour
{
    [SerializeField] private Light spotLight;
    [SerializeField] private Light pointLight;

    [Tooltip("Time between flicker bursts, in seconds.")]
    [SerializeField] private Vector2 pauseRange = new Vector2(0.5f, 3f);

    private float spotIntensity;
    private float pointIntensity;
    private Coroutine flickerRoutine;

    private void OnEnable()
    {
        if (spotLight == null || pointLight == null)
        {
            Debug.LogWarning("Assign both lights to BrokenLightFlicker.", this);
            return;
        }

        spotIntensity = spotLight.intensity;
        pointIntensity = pointLight.intensity;
        flickerRoutine = StartCoroutine(Flicker());
    }

    private void OnDisable()
    {
        if (flickerRoutine == null)
            return;

        StopCoroutine(flickerRoutine);
        flickerRoutine = null;
        SetBrightness(1f);
    }

    private IEnumerator Flicker()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(pauseRange.x, pauseRange.y));

            int flashes = Random.Range(1, 5);
            for (int i = 0; i < flashes; i++)
            {
                float brightness = Random.value < 0.4f ? 0f : Random.Range(0.1f, 0.4f);
                SetBrightness(brightness);
                yield return new WaitForSeconds(Random.Range(0.04f, 0.18f));

                SetBrightness(1f);
                yield return new WaitForSeconds(Random.Range(0.05f, 0.25f));
            }
        }
    }

    private void SetBrightness(float multiplier)
    {
        spotLight.intensity = spotIntensity * multiplier;
        pointLight.intensity = pointIntensity * multiplier;
    }
}
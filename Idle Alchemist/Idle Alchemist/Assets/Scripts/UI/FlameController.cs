using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlameController : MonoBehaviour
{
    /* this script handles the scaling, animation and lights on the flame under the cauldron based on the heat level, AI helped */

    public HeatManager heatManager;
    public Light2D flameLight;
    public SpriteRenderer flameSprite;  

    [Header("Size")]
    public float minScale = 0.6f;               // flame size at 0 heat
    public float maxScale = 1.6f;               // flame size at full heat
    public float smoothing = 4f;                // smoothing between heat changes

    [Header("Movement")]
    public float swayAmount = 0.05f;            // sideways drift distance
    public float swaySpeed = 1.5f;
    public float tiltAmount = 4f;               // degrees of rotation wobble
    public float flickerAmount = 0.08f;         // how much the height pulses
    public float flickerSpeed = 6f;

    [Header("Light")]
    public float minIntensity = 0f;
    public float maxIntensity = 50f;
    public float minLightRadius = 2f;
    public float maxLightRadius = 4f;

    [Header("Colour")]          // ew american spellings suck
    public Color coolColor = new Color(1f, 0.6f, 0.2f);
    public Color hotColor = new Color(1f, 0.9f, 0.6f);

    private float smoothedHeat;
    private Vector3 startPos;

    private Vector3 startScale;

    void Start()
    {
        startPos = transform.localPosition;
        startScale = transform.localScale;
    }

    void Update()
    {
        float t = 1f - Mathf.Exp(-smoothing * Time.deltaTime);      // ease towards the real heat value so the flame grows smoothly
        smoothedHeat = Mathf.Lerp(smoothedHeat, heatManager.heat, t);

        float n1 = Noise(swaySpeed, 0f);
        float n2 = Noise(swaySpeed, 10f);
        float n3 = Noise(flickerSpeed, 20f);

        float size = Mathf.Lerp(minScale, maxScale, smoothedHeat);
        float flicker = n3 * flickerAmount * (0.5f + smoothedHeat);     // hotter flames flicker more
        transform.localScale = new Vector3(startScale.x * size * (1f - flicker * 0.5f), startScale.y * size * (1f + flicker), startScale.z);

        transform.localPosition = startPos + new Vector3(n1 * swayAmount, 0f, 0f);
        transform.localRotation = Quaternion.Euler(0f, 0f, n2 * tiltAmount);

        if (flameLight != null)     // light
        {
            float lightFlicker = 1f + n3 * 0.1f;
            flameLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, smoothedHeat) * lightFlicker;
            flameLight.pointLightOuterRadius = Mathf.Lerp(minLightRadius, maxLightRadius, smoothedHeat);
            flameLight.color = Color.Lerp(coolColor, hotColor, smoothedHeat);
        }

        if (flameSprite != null)
            flameSprite.color = Color.Lerp(coolColor, hotColor, smoothedHeat);
    }

    float Noise(float speed, float offset)
    {
        return (Mathf.PerlinNoise(Time.time * speed, offset) - 0.5f) * 2f;
    }
}

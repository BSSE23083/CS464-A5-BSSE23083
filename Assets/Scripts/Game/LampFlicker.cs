using UnityEngine;

// Makes a lamp breathe a little. Perlin noise is smooth, Random.value would jitter.
[RequireComponent(typeof(Light))]
public class LampFlicker : MonoBehaviour
{
    [SerializeField] float amount = 0.15f;
    [SerializeField] float speed = 1.5f;
    [SerializeField] float seed = 7f;

    Light lamp;
    float baseIntensity;

    void Awake()
    {
        lamp = GetComponent<Light>();
        baseIntensity = lamp.intensity;
    }

    void Update()
    {
        float noise = Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;
        lamp.intensity = baseIntensity * (1f + noise * amount);
    }
}

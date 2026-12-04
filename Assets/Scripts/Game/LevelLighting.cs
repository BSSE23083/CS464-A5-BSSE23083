using System;
using UnityEngine;
using UnityEngine.Rendering;

// Sets the sun, ambient and fog for the scene from one row per build index.
// Row 0 is the menu, rows 1-5 are the levels. Credits uses the menu row.
public class LevelLighting : MonoBehaviour
{
    [Serializable]
    public struct Look
    {
        public string mood;
        public Color sun;
        public float intensity;
        public Color ambient;
        public Color fog;
        public float fogDensity;
    }

    [SerializeField] Light sun;
    [SerializeField] Look[] looks =
    {
        new Look { mood = "lights on", sun = Hex("FFFFFF"), intensity = 0.60f, ambient = Hex("4A5568"), fog = Hex("000000"), fogDensity = 0f },
        new Look { mood = "dusk", sun = Hex("FFB36B"), intensity = 1.00f, ambient = Hex("5B6A8A"), fog = Hex("8C8FA6"), fogDensity = 0f },
        new Look { mood = "evening", sun = Hex("E08A5A"), intensity = 0.75f, ambient = Hex("4A5878"), fog = Hex("6E6A7C"), fogDensity = 0.008f },
        new Look { mood = "midnight", sun = Hex("5A6C9C"), intensity = 0.30f, ambient = Hex("1E2640"), fog = Hex("0C1220"), fogDensity = 0.015f },
        new Look { mood = "cold", sun = Hex("A8D8FF"), intensity = 0.55f, ambient = Hex("2E4A66"), fog = Hex("102A40"), fogDensity = 0.020f },
        new Look { mood = "storm", sun = Hex("C0C8D8"), intensity = 0.45f, ambient = Hex("4A5462"), fog = Hex("353B44"), fogDensity = 0.028f },
    };

    public Light Sun => sun;
    public float SunIntensity { get; private set; }

    void Awake() => Apply(gameObject.scene.buildIndex);

    public void Apply(int index)
    {
        if (index < 0 || index >= looks.Length) index = 0;
        Look look = looks[index];

        // with the Source on Skybox the ambient colour is ignored
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = look.ambient;
        RenderSettings.fog = look.fogDensity > 0f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogColor = look.fog;
        RenderSettings.fogDensity = look.fogDensity;

        SunIntensity = look.intensity;
        if (sun == null) return;
        sun.color = look.sun;
        sun.intensity = look.intensity;
    }

    static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        return c;
    }
}

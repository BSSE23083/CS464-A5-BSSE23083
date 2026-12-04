using System.Collections;
using UnityEngine;

// The first two seconds: the sun comes up and the door opens by itself.
// Both are coroutines so the player can already move.
public class LevelIntro : MonoBehaviour
{
    [SerializeField] LevelLighting lighting;
    [SerializeField] Door door;
    [SerializeField] float sunTime = 1.5f;
    [SerializeField] float doorAtSeconds = 0.9f;

    void Start()
    {
        StartCoroutine(SunUp());
        if (door != null) StartCoroutine(OpenDoor());
    }

    IEnumerator SunUp()
    {
        Light sun = lighting.Sun;
        float target = lighting.SunIntensity;
        float t = 0f;
        while (t < sunTime)
        {
            t += Time.deltaTime;
            sun.intensity = Mathf.SmoothStep(0f, target, t / sunTime);
            yield return null;
        }
        sun.intensity = target;
    }

    IEnumerator OpenDoor()
    {
        yield return new WaitForSeconds(doorAtSeconds);
        door.SetOpen(true);
    }
}

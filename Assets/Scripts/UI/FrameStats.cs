using TMPro;
using Unity.Profiling;
using UnityEngine;

// Frame time, batches and GC bytes on the HUD, read from the same counters
// the Profiler uses. Only shows in a development build (and the editor).
public class FrameStats : MonoBehaviour
{
    [SerializeField] TMP_Text label;
    [SerializeField] float interval = 0.25f; // four labels a second

    ProfilerRecorder batches;
    ProfilerRecorder gcAlloc;

    float timer;
    float sum;
    int frames;
    float worst;
    long gcMax;

    void Awake()
    {
        if (!Debug.isDebugBuild) gameObject.SetActive(false);
    }

    void OnEnable()
    {
        // names have to be exact, a wrong one just reads 0
        batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        gcAlloc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
    }

    void OnDisable()
    {
        batches.Dispose();
        gcAlloc.Dispose();
    }

    void Update()
    {
        float ms = Time.unscaledDeltaTime * 1000f;
        sum += ms;
        frames++;
        // skip the first second, that's just the scene loading
        if (Time.timeSinceLevelLoad > 1f && ms > worst) worst = ms;
        if (gcAlloc.LastValue > gcMax) gcMax = gcAlloc.LastValue;

        timer += Time.unscaledDeltaTime;
        if (timer < interval) return;

        // SetText with numbers doesn't make a new string
        label.SetText("{0:1} ms avg   {1:1} ms worst\n{2} batches\n{3} B GC", sum / frames, worst, batches.LastValue, gcMax);
        timer = 0f;
        sum = 0f;
        frames = 0;
        gcMax = 0;
    }
}

using UnityEngine;

// Spin and bob with plain maths, no clip. bobPhase keeps a row of loot out of step.
public class PickupSpin : MonoBehaviour
{
    [SerializeField] Transform visual;
    [SerializeField] float degreesPerSecond = 90f;
    [SerializeField] float bobHeight = 0.12f;
    [SerializeField] float bobSpeed = 1.5f; // bobs a second
    [SerializeField] float bobPhase = 0f;  // radians

    Vector3 startPos;

    void Start() => startPos = visual.localPosition;

    void Update()
    {
        visual.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        float bob = Mathf.Sin(Time.time * bobSpeed * 2f * Mathf.PI + bobPhase) * bobHeight;
        visual.localPosition = startPos + Vector3.up * bob;
    }

    public void SetPhase(float phase) => bobPhase = phase;
}

using UnityEngine;

// The pickup bursts are made once at Start and reused.
// A burst switches itself off when it ends (Stop Action: Disable), so it's free again.
public class BurstPool : MonoBehaviour
{
    [SerializeField] ParticleSystem prefab;
    [SerializeField] int prewarm = 4;

    ParticleSystem[] bursts;

    void Start()
    {
        bursts = new ParticleSystem[prewarm];
        for (int i = 0; i < prewarm; i++)
        {
            bursts[i] = Instantiate(prefab, transform);
            bursts[i].gameObject.SetActive(false);
        }
    }

    public void Play(Vector3 position)
    {
        foreach (var burst in bursts)
        {
            if (burst.gameObject.activeSelf) continue;
            burst.transform.position = position;
            burst.gameObject.SetActive(true);
            burst.Play();
            return;
        }
        // all busy, just skip this one
    }
}

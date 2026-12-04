using UnityEngine;

// The spin and bob are in PickupSpin, this only handles picking it up.
public class Loot : MonoBehaviour
{
    [SerializeField] LevelGoal goal;
    [SerializeField] AudioClip pickupClip;
    [SerializeField] BurstPool pool;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<Health>() == null) return;

        // sound goes through the SfxPlayer so it isn't cut off when this is switched off
        SfxPlayer.Instance.Play(pickupClip);
        pool.Play(transform.position);
        goal.Collect();
        gameObject.SetActive(false); // not Destroy, so there's nothing to collect
    }
}

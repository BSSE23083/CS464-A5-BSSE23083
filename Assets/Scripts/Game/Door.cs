using UnityEngine;
using UnityEngine.InputSystem;

// The script only decides when the door opens. How it swings is in the
// two clips (Door_Open, Door_Close) on the Animator.
[RequireComponent(typeof(Animator))]
public class Door : MonoBehaviour
{
    static readonly int OpenId = Animator.StringToHash("Open");

    [SerializeField] float range = 3f;
    [SerializeField] float closeDelay = 1.5f; // enough time to walk through
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip openClip;
    [SerializeField] AudioClip shutClip;
    [SerializeField] GameObject prompt; // "Press E to open" above the door

    Animator animator;
    Transform player;
    float leftAt = -1f;

    public bool IsOpen { get; private set; }

    void Awake() => animator = GetComponent<Animator>();

    void Start()
    {
        var health = FindFirstObjectByType<Health>();
        if (health != null) player = health.transform;
        prompt.SetActive(false);
    }

    // everything that opens or closes the door goes through here
    public void SetOpen(bool value)
    {
        IsOpen = value;
        leftAt = -1f;
        animator.SetBool(OpenId, value);
    }

    void Update()
    {
        if (player == null || PauseMenu.IsPaused) return;

        bool near = (player.position - transform.position).sqrMagnitude < range * range;

        if (near && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            SetOpen(!IsOpen);

        // only show it when you're close and the door is shut
        prompt.SetActive(near && !IsOpen);

        // closes on its own once the player has been through and walked away
        if (near) leftAt = Time.time;
        else if (IsOpen && leftAt > 0f && Time.time - leftAt > closeDelay)
            SetOpen(false);
    }

    // called by the Animation Event in each clip
    public void DoorSound(string id)
    {
        if (id == "door-open") source.PlayOneShot(openClip);
        else if (id == "door-shut") source.PlayOneShot(shutClip);
    }
}

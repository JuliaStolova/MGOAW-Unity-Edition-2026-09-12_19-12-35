using UnityEngine;

// The player's hearts. One heart takes two hits, so health is counted in half hearts.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHearts = 5;
    [SerializeField] private float protectionAfterHit = 0.87f;
    [SerializeField] private AudioClip hurtSound;

    // Static, because every scene has its own Player object and the damage has to survive going through a door.
    private static int lostHalfHearts;

    private AudioSource audioSource;
    private float protectedUntil;

    public int HalfHearts => Mathf.Max(0, MaxHalfHearts - lostHalfHearts);
    public int MaxHalfHearts => maxHearts * 2;
    public bool IsProtected => Time.time < protectedUntil;

    // The solid collider, not the trigger that marks the attack range.
    public Collider2D Body { get; private set; }

    // Start with full health on every Play, even when domain reload is turned off in the editor.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        lostHalfHearts = 0;
    }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        foreach (Collider2D candidate in GetComponents<Collider2D>())
        {
            if (!candidate.isTrigger) Body = candidate;
        }
        if (Body == null) Debug.LogWarning($"{name}: no solid collider found, enemies cannot touch the player", this);
    }

    public void TakeHit()
    {
        if (HalfHearts <= 0 || IsProtected) return;

        lostHalfHearts++;
        protectedUntil = Time.time + protectionAfterHit;
        if (audioSource != null && hurtSound != null) audioSource.PlayOneShot(hurtSound);

        Debug.Log($"Player hit, {HalfHearts / 2f} of {maxHearts} hearts left");
        if (HalfHearts == 0) Debug.Log("Player has no hearts left; death is not implemented yet");
    }
}

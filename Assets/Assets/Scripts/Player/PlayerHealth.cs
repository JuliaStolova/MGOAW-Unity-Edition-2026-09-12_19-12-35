using UnityEngine;

// The player's hearts. One heart takes two hits, so health is counted in half hearts.
public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHearts = 5;
    [SerializeField] private float protectionAfterHit = 0.87f;
    [SerializeField] private AudioClip hurtSound;

    private AudioSource audioSource;
    private int halfHearts;
    private float protectedUntil;

    public int HalfHearts => halfHearts;
    public int MaxHalfHearts => maxHearts * 2;
    public bool IsProtected => Time.time < protectedUntil;

    // The solid collider, not the trigger that marks the attack range.
    public Collider2D Body { get; private set; }

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        halfHearts = MaxHalfHearts;

        foreach (Collider2D candidate in GetComponents<Collider2D>())
        {
            if (!candidate.isTrigger) Body = candidate;
        }
        if (Body == null) Debug.LogWarning($"{name}: no solid collider found, enemies cannot touch the player", this);
    }

    public void TakeHit()
    {
        if (halfHearts <= 0 || IsProtected) return;

        halfHearts--;
        protectedUntil = Time.time + protectionAfterHit;
        if (audioSource != null && hurtSound != null) audioSource.PlayOneShot(hurtSound);

        Debug.Log($"Player hit, {halfHearts / 2f} of {maxHearts} hearts left");
        if (halfHearts == 0) Debug.Log("Player has no hearts left; death is not implemented yet");
    }
}

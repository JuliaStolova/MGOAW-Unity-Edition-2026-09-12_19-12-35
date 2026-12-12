using System.Collections;
using UnityEngine;

public class SceneDoor : MonoBehaviour
{
    [SerializeField] private string targetScene;
    [SerializeField] private SpriteRenderer doorRenderer;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    [SerializeField] private float pauseAfterOpen = 0.5f;

    private AudioSource audioSource;
    private bool used;

    private void Awake()
    {
        if (doorRenderer == null)
            doorRenderer = GetComponentInParent<SpriteRenderer>();

        audioSource = GetComponent<AudioSource>(); // teď se načte vždy
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;

        PlayerMovement player = other.GetComponentInParent<PlayerMovement>();
        if (player == null) return;

        used = true;
        StartCoroutine(EnterDoor(player));
    }

    private IEnumerator EnterDoor(PlayerMovement player)
    {
        player.CanMove = false;

        if (openSprite != null && doorRenderer != null)
            doorRenderer.sprite = openSprite;
        if (audioSource != null && openSound != null)
            audioSource.PlayOneShot(openSound);

        yield return new WaitForSeconds(pauseAfterOpen);

        if (audioSource != null && closeSound != null)
            audioSource.PlayOneShot(closeSound);

        SceneFader.Instance.ShowBlack();

        float closeTime = closeSound != null ? closeSound.length : 0f;
        yield return new WaitForSeconds(closeTime);

        SceneFader.Instance.LoadScene(targetScene, 0f);
    }
}
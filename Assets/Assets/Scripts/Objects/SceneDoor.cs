using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class SceneDoor : MonoBehaviour
{
    [SerializeField] private string targetScene;
    [SerializeField] private SpriteRenderer doorRenderer;
    [SerializeField] private Sprite openSprite;
    [SerializeField] private AudioClip openSound;
    [SerializeField] private AudioClip closeSound;
    [SerializeField] private float pauseAfterOpen = 0.5f;
    [Tooltip("Where the player appears when they arrive from the target scene. Keep it outside the trigger.")]
    [SerializeField] private Transform exitPoint;

    // Scene the player left through a door; null when the game starts directly in a scene.
    private static string previousScene;

    private AudioSource audioSource;
    private bool used;

    private void Awake()
    {
        if (doorRenderer == null)
            doorRenderer = GetComponentInParent<SpriteRenderer>();

        audioSource = GetComponent<AudioSource>(); // teď se načte vždy

        if (exitPoint != null && !string.IsNullOrEmpty(previousScene) && previousScene == targetScene)
            PlacePlayerAtExit();
    }

    // Static fields survive between Play sessions when domain reload is off.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetPreviousScene()
    {
        previousScene = null;
    }

    // Runs in Awake, before RoomCamera.Start picks the room the player is in.
    private void PlacePlayerAtExit()
    {
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player == null)
        {
            Debug.LogWarning($"SceneDoor '{name}': no player in the scene to place at the exit point.", this);
            return;
        }

        Vector3 position = exitPoint.position;
        position.z = player.transform.position.z;
        player.transform.position = position;
        Physics2D.SyncTransforms();
        StartCoroutine(WaitForKeyRelease(player));
    }

    // Without this, holding the key walks the player straight back through the door they came from.
    private IEnumerator WaitForKeyRelease(PlayerMovement player)
    {
        player.CanMove = false;
        while (IsMoveKeyHeld())
            yield return null;
        player.CanMove = true;
    }

    private static bool IsMoveKeyHeld()
    {
        Keyboard kb = Keyboard.current;
        return kb != null && (kb.wKey.isPressed || kb.aKey.isPressed || kb.sKey.isPressed || kb.dKey.isPressed);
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

        previousScene = gameObject.scene.name;
        SceneFader.Instance.LoadScene(targetScene, 0f);
    }
}
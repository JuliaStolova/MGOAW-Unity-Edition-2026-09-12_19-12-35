using System.Collections;
using UnityEngine;

// When the hearts run out, the player disappears for a moment and wakes up at home with full health, as in Scratch.
[RequireComponent(typeof(PlayerHealth))]
public class PlayerDeath : MonoBehaviour
{
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private float pauseBeforeRespawn = 2f;
    [SerializeField] private string respawnScene = "House";
    [Tooltip("Where the player wakes up in the respawn scene.")]
    [SerializeField] private Vector2 respawnPosition = Vector2.zero;

    private PlayerHealth health;
    private bool isDead;

    public bool IsDead => isDead;

    private void Awake()
    {
        health = GetComponent<PlayerHealth>();
    }

    // Health survives scene changes, so arriving in the respawn scene without hearts means the player has just died.
    private void Start()
    {
        if (health.HalfHearts > 0 || gameObject.scene.name != respawnScene) return;

        // Runs after SceneDoor.Awake, which may have put the player at the door.
        transform.position = new Vector3(respawnPosition.x, respawnPosition.y, transform.position.z);
        Physics2D.SyncTransforms();
        health.RestoreFull();
    }

    // Checking the health instead of waiting for a hit also covers a door that changed the scene during the death.
    private void Update()
    {
        if (!isDead && health.HalfHearts <= 0) StartCoroutine(Die());
    }

    private IEnumerator Die()
    {
        isDead = true;
        TurnOffPlayer();

        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null && deathSound != null) audioSource.PlayOneShot(deathSound);

        yield return new WaitForSeconds(pauseBeforeRespawn);

        if (SceneFader.Instance == null)
        {
            Debug.LogWarning($"{name}: no SceneFader in the scene, the player cannot respawn", this);
            yield break;
        }
        SceneFader.Instance.LoadScene(respawnScene, 0f);
    }

    // Turns the components off instead of using CanMove, which a taunt or a door could switch back on.
    // Nothing turns them on again: the respawn scene has its own Player object.
    private void TurnOffPlayer()
    {
        if (TryGetComponent(out PlayerMovement movement)) movement.enabled = false;
        if (TryGetComponent(out PlayerAttack attack)) attack.enabled = false;
        if (TryGetComponent(out PlayerTaunts taunts)) taunts.enabled = false;
        if (TryGetComponent(out Rigidbody2D body)) body.simulated = false;

        SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null) spriteRenderer.enabled = false;
    }
}

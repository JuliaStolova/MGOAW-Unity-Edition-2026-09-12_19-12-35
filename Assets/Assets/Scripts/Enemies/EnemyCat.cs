using System.Collections;
using UnityEngine;

// A cat that waits, then slides to where the player was, or to a random spot when the player is far away.
// It is active only while the player is in its room, and comes back every time the room is entered.
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyCat : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 1;

    [Header("Movement")]
    [SerializeField] private float waitBeforeMove = 2f;
    [SerializeField] private float sightRange = 6.67f;
    [SerializeField] private float chaseDuration = 3f;
    [SerializeField] private float restAfterChase = 1f;
    [SerializeField] private float wanderDuration = 4f;

    [Header("Room")]
    [SerializeField] private Vector2 roomSize = new Vector2(16f, 12f);
    [SerializeField] private Vector2 firstRoomCenter = Vector2.zero;
    [SerializeField] private float roomMargin = 1.5f;
    [SerializeField] private float minSpawnDistance = 5f;

    [Header("Sprites")]
    [SerializeField] private Sprite[] walkSprites;
    [Tooltip("Shown after the first hit. Leave empty if the cat looks the same.")]
    [SerializeField] private Sprite[] damagedSprites;
    [SerializeField] private Sprite captureSprite;
    [SerializeField] private float frameDuration = 0.5f;
    [SerializeField] private float captureDuration = 0.5f;

    private const int SpawnAttempts = 30;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Collider2D bodyCollider;

    private PlayerHealth player;
    private PlayerAttack playerAttack;

    private Vector2Int homeRoom;
    private bool isActive;
    private int health;
    private float animationTime;

    public int Health => health;
    public bool CanBeHit => isActive && health > 0;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        bodyCollider = GetComponent<Collider2D>();

        homeRoom = GetRoomIndex(transform.position);
        Hide();
    }

    private void Start()
    {
        player = FindAnyObjectByType<PlayerHealth>();
        if (player == null)
        {
            Debug.LogWarning($"{name}: no PlayerHealth in the scene, the cat stays hidden", this);
            enabled = false;
            return;
        }

        playerAttack = player.GetComponent<PlayerAttack>();
    }

    private void Update()
    {
        bool playerInRoom = GetRoomIndex(player.transform.position) == homeRoom;
        if (playerInRoom && !isActive) Appear();
        else if (!playerInRoom && isActive) Hide();

        if (!CanBeHit) return;

        spriteRenderer.flipX = player.transform.position.x < transform.position.x;
        Animate();
        HurtPlayerOnTouch();
    }

    public void TakeHit()
    {
        if (!CanBeHit) return;

        health--;
        if (health > 0) return;

        StopAllCoroutines();
        StartCoroutine(Capture());
    }

    private void Appear()
    {
        isActive = true;
        health = maxHealth;
        animationTime = 0f;

        Vector2 spawn = PickSpawnPoint();
        transform.position = new Vector3(spawn.x, spawn.y, transform.position.z);
        rb.position = spawn;

        spriteRenderer.enabled = true;
        bodyCollider.enabled = true;
        StartCoroutine(Behave());
    }

    private void Hide()
    {
        StopAllCoroutines();
        isActive = false;
        spriteRenderer.enabled = false;
        bodyCollider.enabled = false;
    }

    private IEnumerator Behave()
    {
        while (true)
        {
            yield return new WaitForSeconds(waitBeforeMove);

            Vector2 playerPosition = player.transform.position;
            if (Vector2.Distance(rb.position, playerPosition) < sightRange)
            {
                yield return Glide(playerPosition, chaseDuration);
                yield return new WaitForSeconds(restAfterChase);
            }
            else
            {
                yield return Glide(RandomPointInRoom(), wanderDuration);
            }
        }
    }

    private IEnumerator Glide(Vector2 target, float duration)
    {
        Vector2 start = rb.position;
        float t = 0f;
        while (t < duration)
        {
            yield return new WaitForFixedUpdate();
            t += Time.fixedDeltaTime;
            rb.MovePosition(Vector2.Lerp(start, target, t / duration));
        }
    }

    // The cat stays active but hidden afterwards, so it returns only when the room is entered again.
    private IEnumerator Capture()
    {
        bodyCollider.enabled = false;
        if (captureSprite != null) spriteRenderer.sprite = captureSprite;

        yield return new WaitForSeconds(captureDuration);

        spriteRenderer.enabled = false;
    }

    private void Animate()
    {
        bool showDamaged = health < maxHealth && damagedSprites != null && damagedSprites.Length > 0;
        Sprite[] sprites = showDamaged ? damagedSprites : walkSprites;
        if (sprites == null || sprites.Length == 0) return;

        animationTime += Time.deltaTime;
        spriteRenderer.sprite = sprites[(int)(animationTime / frameDuration) % sprites.Length];
    }

    private void HurtPlayerOnTouch()
    {
        // As in Scratch, an attacking player is safe.
        if (playerAttack != null && playerAttack.IsAttacking) return;
        if (player.Body != null && bodyCollider.IsTouching(player.Body)) player.TakeHit();
    }

    private Vector2 PickSpawnPoint()
    {
        Vector2 playerPosition = player.transform.position;
        Vector2 best = RandomPointInRoom();
        for (int i = 0; i < SpawnAttempts; i++)
        {
            if (Vector2.Distance(best, playerPosition) >= minSpawnDistance) break;

            Vector2 candidate = RandomPointInRoom();
            if (Vector2.Distance(candidate, playerPosition) > Vector2.Distance(best, playerPosition)) best = candidate;
        }
        return best;
    }

    private Vector2 RandomPointInRoom()
    {
        Vector2 center = firstRoomCenter + new Vector2(homeRoom.x * roomSize.x, homeRoom.y * roomSize.y);
        Vector2 half = roomSize / 2f - Vector2.one * roomMargin;
        return center + new Vector2(Random.Range(-half.x, half.x), Random.Range(-half.y, half.y));
    }

    // Same grid as RoomCamera.
    private Vector2Int GetRoomIndex(Vector2 position)
    {
        Vector2 local = position - firstRoomCenter;
        return new Vector2Int(Mathf.FloorToInt(local.x / roomSize.x + 0.5f), Mathf.FloorToInt(local.y / roomSize.y + 0.5f));
    }
}

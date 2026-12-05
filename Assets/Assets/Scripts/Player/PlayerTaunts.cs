using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerTaunts : MonoBehaviour
{
    [SerializeField] private Sprite[] tauntSprites;
    [SerializeField] private AudioClip tauntSound;
    [SerializeField] private float tauntDuration = 0.5f;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private PlayerMovement movement;
    private PlayerAttack attack;
    private AudioSource audioSource;
    private bool isTaunting;

    public bool IsTaunting => isTaunting;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        movement = GetComponent<PlayerMovement>();
        attack = GetComponent<PlayerAttack>();
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isTaunting) return;
        if (attack.IsAttacking) return;

        Keyboard kb = Keyboard.current;
        if (kb == null) return;
        if (kb.tKey.wasPressedThisFrame) StartCoroutine(Taunt());
        
    }

    private IEnumerator Taunt()
    {
        isTaunting = true;
        movement.CanMove = false;
        animator.enabled = false;

        bool previousFlip = spriteRenderer.flipX;
        spriteRenderer.flipX = false;

        if (tauntSprites.Length > 0) spriteRenderer.sprite = tauntSprites[Random.Range(0, tauntSprites.Length)];
        if (audioSource != null && tauntSound != null) audioSource.PlayOneShot(tauntSound);

        yield return new WaitForSeconds(tauntDuration);

        spriteRenderer.flipX = previousFlip;
        animator.enabled = true;
        movement.CanMove = true;
        isTaunting = false;
    }
}

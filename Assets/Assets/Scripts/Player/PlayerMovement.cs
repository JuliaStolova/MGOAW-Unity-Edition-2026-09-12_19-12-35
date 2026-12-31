using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Pohyb")]
    public float stepDistance = 0.8f;
    public float moveDuration = 0.05f;
    public float waitDuration = 0.15f;

    public bool CanMove {get;set;} = true;

    private static readonly int IsWalkingHash = Animator.StringToHash("IsWalking");

    private bool isWalking;

    private Rigidbody2D rb;
    private Vector2 input;

    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private float idleTimer;
    private const float IdleDelay = 0.1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f; // žádná gravitace, hráč nepadá
        rb.freezeRotation = true; // hráč se neotáčí při kolizích

        if(spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if(animator==null) animator = GetComponentInChildren<Animator>();
    }
    

    // Update is called once per frame
    void Update()
    {
       Keyboard kb = Keyboard.current;
       if (kb==null) return;

       input = Vector2.zero;

       if(kb.wKey.isPressed) input.y += 1f;
       if(kb.sKey.isPressed) input.y -= 1f;
       if(kb.dKey.isPressed) input.x += 1f;
       if(kb.aKey.isPressed) input.x -= 1f;

       input = input.normalized;
       if(!CanMove || InventoryUI.IsSelecting) input = Vector2.zero;

       if(!isWalking&&input!=Vector2.zero) StartCoroutine(Step(input));
       
       if (input != Vector2.zero) idleTimer = 0f;
       else idleTimer += Time.deltaTime;
       
       animator.SetBool(IsWalkingHash, idleTimer < IdleDelay);
        
    }

    private IEnumerator Step(Vector2 direction)
    {
        isWalking = true;
        
        if(input.x<0f) spriteRenderer.flipX = true;
        else if (input.x>0f) spriteRenderer.flipX = false;

        Vector2 start = rb.position;
        Vector2 target = start+direction*stepDistance;

        float t = 0f;
        while (t<moveDuration)
        {
            t+=Time.fixedDeltaTime;
            rb.MovePosition(Vector2.Lerp(start, target, Mathf.Clamp01(t/moveDuration)));
            yield return new WaitForFixedUpdate();
        }

        yield return new WaitForSeconds(waitDuration);

        isWalking = false;
    }
}

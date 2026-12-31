using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class PlayerAttack : MonoBehaviour
{

    private static readonly int AttackSideHash = Animator.StringToHash("AttackSide");
    private static readonly int AttackSideVariantHash = Animator.StringToHash("AttackSideVariant");
    private static readonly int AttackDownHash = Animator.StringToHash("AttackDown");
    private static readonly int AttackUpHash = Animator.StringToHash("AttackUp");

    [SerializeField] public CircleCollider2D attackRange;

    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private PlayerMovement movement;
    private bool isAttacking;
    private PlayerTaunts taunt;

    private float[] sideAttackDuration = new float[3];
    private float upAttackDuration;
    private float downAttackDuration;

    private readonly HashSet<EnemyCat> catsHit = new HashSet<EnemyCat>();

    public bool IsAttacking => isAttacking;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        movement = GetComponent<PlayerMovement>();
        taunt = GetComponent<PlayerTaunts>();

        sideAttackDuration[0] = GetClipLength("AttackSide1");
        sideAttackDuration[1] = GetClipLength("AttackSide2");
        sideAttackDuration[2] = GetClipLength("AttackSide3");
        upAttackDuration = GetClipLength("AttackUp");
        downAttackDuration = GetClipLength("AttackDown");
    }

    // Update is called once per frame
    private void Update()
    {
        if(isAttacking) return;
        if (taunt != null && taunt.IsTaunting) return;

        Keyboard kb = Keyboard.current;
        if(kb==null) return;

        if (kb.jKey.wasPressedThisFrame) {
            spriteRenderer.flipX=true;
            StartSideAttack();
        }

        if (kb.lKey.wasPressedThisFrame)
        {
            spriteRenderer.flipX=false;
            StartSideAttack();
        }

        if (kb.iKey.wasPressedThisFrame) StartCoroutine(Attack(AttackUpHash, upAttackDuration));
        if (kb.kKey.wasPressedThisFrame) StartCoroutine(Attack(AttackDownHash, downAttackDuration));
    
    }

    private IEnumerator Attack(int triggerHash, float duration)
    {
        isAttacking = true;
        movement.CanMove = false;

        animator.SetTrigger(triggerHash);
        HitTrees();

        // Cats can also slide into the punch, so check for them until it ends.
        catsHit.Clear();
        float endTime = Time.time + duration;
        while (Time.time < endTime)
        {
            HitCats();
            yield return null;
        }

        animator.ResetTrigger(triggerHash);

        movement.CanMove = true;
        isAttacking = false;
    }

    private float GetClipLength(string clipName)
    {
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName) return clip.length;
        }

        Debug.LogWarning($"Klip '{clipName}' nenalezen, používám 0.4 s");
        return 0.4f;
    }

    private void StartSideAttack()
    {
        int variant = Random.Range(1,4);
        animator.SetInteger(AttackSideVariantHash, variant);
        StartCoroutine(Attack(AttackSideHash, sideAttackDuration[variant-1]));
    }

    private void HitTrees()
    {
        Vector2 center = attackRange.bounds.center;
        float radius = attackRange.bounds.extents.x;

        foreach (Collider2D collider in Physics2D.OverlapCircleAll(center, radius))
        {
            Tree tree = collider.GetComponentInParent<Tree>();
            if (tree != null) tree.Hit();
        }
    }

    // One punch hits each cat only once.
    private void HitCats()
    {
        Vector2 center = attackRange.bounds.center;
        float radius = attackRange.bounds.extents.x;

        foreach (Collider2D collider in Physics2D.OverlapCircleAll(center, radius))
        {
            EnemyCat cat = collider.GetComponentInParent<EnemyCat>();
            if (cat != null && cat.CanBeHit && catsHit.Add(cat)) cat.TakeHit();
        }
    }
}

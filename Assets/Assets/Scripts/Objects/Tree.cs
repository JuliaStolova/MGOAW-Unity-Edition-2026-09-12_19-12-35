using UnityEngine;

public class Tree : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject stickPrefab;
    public float dropChance = 0.5f;
    public float appleChance = 0.5f;
    public float cooldown = 120f;
    public float minDropDistance = 1.2f;
    public float maxDropDistance = 2f;
    public Vector2 dropCenterOffset = new Vector2(0f, -1f);

    private static readonly int ShakeHash = Animator.StringToHash("Shake");
    private static readonly int OnCooldownHash = Animator.StringToHash("OnCooldown");

    private Animator animator;
    private float nextDropTime;
    private float cooldownVisualFrom;
    private float shakeDuration;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();

        shakeDuration = Mathf.Max(GetClipLength("Shake"), GetClipLength("ShakeCooldown"));
    }

    private void Update()
    {
        bool visualCooldown = Time.time >= cooldownVisualFrom && Time.time < nextDropTime;
        animator.SetBool(OnCooldownHash, visualCooldown);
    }

    // Update is called once per frame
    public void Hit()
    {
        animator.SetTrigger(ShakeHash);

        if (Time.time < nextDropTime) return;
        if (Random.value > dropChance) return;

        GameObject prefab = Random.value < appleChance ? applePrefab : stickPrefab;

        Vector2 center = (Vector2)transform.position + dropCenterOffset;
        float angle = Random.Range(180f, 360f) * Mathf.Deg2Rad;
        Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        float distance = Random.Range(minDropDistance, maxDropDistance);
        Instantiate(prefab, center + direction * distance, Quaternion.identity);

        nextDropTime = Time.time + cooldown;
        cooldownVisualFrom = Time.time + shakeDuration;
    }

    private float GetClipLength(string clipName)
    {
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip.name == clipName) return clip.length;
            
        }
        return 0.5f;
    }
}

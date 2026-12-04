using UnityEngine;

public class Tree : MonoBehaviour
{
    private GameObject applePrefab;
    private GameObject stickPrefab;
    public float dropChance = 0.5f;
    public float appleChance = 0.5f;
    public float cooldown = 120f;
    public float dropRadius = 0.8f;

    private static readonly int ShakeHash = Animator.StringToHash("Shake");

    private Animator animator;
    private float nextDropTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    public void Hit()
    {
        
    }
}

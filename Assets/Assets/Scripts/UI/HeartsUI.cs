using UnityEngine;
using UnityEngine.UI;

// Shows the player's health as full and half hearts. Lost hearts are hidden, starting from the left as in Scratch.
public class HeartsUI : MonoBehaviour
{
    [Tooltip("The heart Images, right to left: the first one is the last to be lost.")]
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite fullHeart;
    [SerializeField] private Sprite halfHeart;

    private PlayerHealth player;
    private int shownHalfHearts = -1;

    private void Start()
    {
        player = FindAnyObjectByType<PlayerHealth>();
        if (player == null)
        {
            Debug.LogWarning("HeartsUI: no PlayerHealth in the scene, so the hearts are not shown.", this);
            Show(0);
            enabled = false;
            return;
        }

        if (fullHeart == null || halfHeart == null) Debug.LogWarning("HeartsUI: the heart sprites are not set.", this);
        if (hearts.Length * 2 < player.MaxHalfHearts)
            Debug.LogWarning($"HeartsUI: {hearts.Length} heart images are set, but the player has {player.MaxHalfHearts / 2} hearts.", this);
    }

    private void Update()
    {
        if (player.HalfHearts != shownHalfHearts) Show(player.HalfHearts);
    }

    private void Show(int halfHearts)
    {
        shownHalfHearts = halfHearts;

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null) continue;

            int left = halfHearts - i * 2; // half hearts that belong to this heart: 2 or more is full, 1 is half
            hearts[i].enabled = left > 0;
            hearts[i].sprite = left >= 2 ? fullHeart : halfHeart;
        }
    }
}

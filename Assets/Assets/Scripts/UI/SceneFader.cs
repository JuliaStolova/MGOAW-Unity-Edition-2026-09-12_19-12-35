using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public class SceneFader : MonoBehaviour
{
    public static SceneFader Instance { get; private set; }

    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float blackHoldDuration = 1f;

    private CanvasGroup canvasGroup;
    private bool isTransitioning;

    private void Awake()
    {
        Instance = this;
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 1f; // black scene on start xd
    }

    private void Start()
    {
        StartCoroutine(IntroSequence());
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }

    public void LoadScene(string sceneName, float delay)
    {
        if (isTransitioning) return;
        StartCoroutine(Transition(sceneName, delay));
    }

    public void ShowBlack()
    {
        canvasGroup.alpha = 1f;
    }

    private IEnumerator IntroSequence()
    {
        yield return new WaitForSeconds(blackHoldDuration);
        yield return Fade(1f, 0f, fadeInDuration);
    }

    private IEnumerator Transition(string sceneName, float delay)
    {
        isTransitioning = true;
        yield return new WaitForSeconds(delay);
        canvasGroup.alpha = 1f;
        yield return null;

        SceneManager.LoadScene(sceneName);
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }
        canvasGroup.alpha = to;
    }
}

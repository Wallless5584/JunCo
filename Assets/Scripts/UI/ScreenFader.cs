using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// A full-screen black image used for the fade to black / fade in when the player dies and respawns.
public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [SerializeField] Image fadeImage;

    void Awake()
    {
        Instance = this;
        SetAlpha(0f);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // 0 = fully visible game, 1 = fully black
    public IEnumerator FadeTo(float targetAlpha, float duration)
    {
        float startAlpha = fadeImage.color.a;
        float time = 0f;
        while (time < duration)
        {
            time += Time.unscaledDeltaTime;
            SetAlpha(Mathf.Lerp(startAlpha, targetAlpha, time / duration));
            yield return null;
        }
        SetAlpha(targetAlpha);
    }

    void SetAlpha(float alpha)
    {
        Color color = fadeImage.color;
        color.a = alpha;
        fadeImage.color = color;
    }
}

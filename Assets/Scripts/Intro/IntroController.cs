using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class IntroController : MonoBehaviour
{
    [System.Serializable]
    public class IntroSlide
    {
        [Header("Image")]
        public Sprite image;

        [Header("Text - German")]
        [TextArea(2, 5)]
        public string germanText;

        [Header("Text - English")]
        [TextArea(2, 5)]
        public string englishText;

        [Header("Voice - German")]
        public AudioClip germanVoiceClip;

        [Header("Voice - English")]
        public AudioClip englishVoiceClip;

        [Header("Timing")]
        [Min(1f)]
        public float duration = 5f;
    }

    [Header("Slides")]
    public List<IntroSlide> slides = new List<IntroSlide>();

    [Header("UI")]
    public Image slideImage;
    public TMP_Text captionText;
    public CanvasGroup introContent;
    public Button skipButton;

    [Header("Animation")]
    [Min(0.1f)]
    public float fadeDuration = 0.8f;

    [Range(1f, 1.15f)]
    public float zoomScale = 1.04f;

    [Header("Scene Transition")]
    public string nextSceneName = "Prologue";

    [Header("Music")]
    public AudioClip introMusic;

    private Coroutine introCoroutine;
    private bool isFinished;

    private void Awake()
    {
        if (skipButton != null)
        {
            skipButton.onClick.AddListener(SkipIntro);
        }

        if (introContent != null)
        {
            introContent.alpha = 0f;
        }
    }

    private void Start()
    {
        if (slideImage == null ||
            captionText == null ||
            introContent == null)
        {
            Debug.LogError(
                "IntroController: UI-Referenzen fehlen!"
            );
            return;
        }

        if (slides == null || slides.Count == 0)
        {
            Debug.LogError(
                "IntroController: Keine Intro-Slides eingetragen!"
            );
            return;
        }

        if (AudioManager.Instance != null && introMusic != null)
        {
            AudioManager.Instance.PlayMusic(introMusic);
        }

        introCoroutine = StartCoroutine(PlayIntro());
    }

    private IEnumerator PlayIntro()
    {
        foreach (IntroSlide slide in slides)
        {
            if (isFinished)
                yield break;

            if (slide == null)
                continue;

            // Bild und Text setzen
            slideImage.sprite = slide.image;
            slideImage.enabled = slide.image != null;

            captionText.text = GetLocalizedText(slide);

            RectTransform imageTransform =
                slideImage.rectTransform;

            imageTransform.localScale = Vector3.one;

            // Passende Voice für die aktuelle Sprache abspielen
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopVoice();

                AudioClip voiceClip = GetLocalizedVoice(slide);

                if (voiceClip != null)
                {
                    AudioManager.Instance.PlayVoice(voiceClip);
                }
            }

            float duration = Mathf.Max(1f, slide.duration);

            float fade = Mathf.Min(
                fadeDuration,
                duration * 0.5f
            );

            float holdDuration = Mathf.Max(
                0f,
                duration - 2f * fade
            );

            // Einblenden
            yield return Fade(0f, 1f, fade);

            if (isFinished)
                yield break;

            // Leichter Zoom
            yield return AnimateZoom(
                imageTransform,
                holdDuration
            );

            if (isFinished)
                yield break;

            // Ausblenden
            yield return Fade(1f, 0f, fade);

            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopVoice();
            }
        }

        if (!isFinished)
        {
            LoadNextScene();
        }
    }

    private string GetLocalizedText(IntroSlide slide)
    {
        bool isGerman = IsGermanSelected();

        return isGerman
            ? slide.germanText
            : slide.englishText;
    }

    private AudioClip GetLocalizedVoice(IntroSlide slide)
    {
        bool isGerman = IsGermanSelected();

        return isGerman
            ? slide.germanVoiceClip
            : slide.englishVoiceClip;
    }

    private bool IsGermanSelected()
    {
        if (LanguageManager.Instance == null)
            return true;

        return LanguageManager.Instance.CurrentLanguage ==
               LanguageManager.Language.German;
    }

    private IEnumerator Fade(
        float startAlpha,
        float endAlpha,
        float duration)
    {
        introContent.alpha = startAlpha;

        if (duration <= 0f)
        {
            introContent.alpha = endAlpha;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (isFinished)
                yield break;

            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            introContent.alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                progress
            );

            yield return null;
        }

        introContent.alpha = endAlpha;
    }

    private IEnumerator AnimateZoom(
        RectTransform imageTransform,
        float duration)
    {
        if (duration <= 0f)
            yield break;

        float elapsed = 0f;

        Vector3 startScale = Vector3.one;
        Vector3 endScale = Vector3.one * zoomScale;

        while (elapsed < duration)
        {
            if (isFinished)
                yield break;

            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            imageTransform.localScale = Vector3.Lerp(
                startScale,
                endScale,
                progress
            );

            yield return null;
        }

        imageTransform.localScale = endScale;
    }

    public void SkipIntro()
    {
        if (isFinished)
            return;

        isFinished = true;

        if (introCoroutine != null)
        {
            StopCoroutine(introCoroutine);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopVoice();
        }

        LoadNextScene();
    }

    private void LoadNextScene()
    {
        if (string.IsNullOrWhiteSpace(nextSceneName))
        {
            Debug.LogError(
                "IntroController: Next Scene Name fehlt!"
            );
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError(
                "IntroController: Szene nicht verfügbar: " +
                nextSceneName
            );
            return;
        }

        isFinished = true;

        SceneManager.LoadScene(nextSceneName);
    }

    private void OnDestroy()
    {
        if (skipButton != null)
        {
            skipButton.onClick.RemoveListener(SkipIntro);
        }
    }
}
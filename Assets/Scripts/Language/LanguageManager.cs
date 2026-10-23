using UnityEngine;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance;

    public enum Language
    {
        German,
        English
    }

    [Header("Current Language")]
    public Language CurrentLanguage = Language.German;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetLanguage(Language newLanguage)
    {
        CurrentLanguage = newLanguage;

        LocalizedText[] allTexts = FindObjectsByType<LocalizedText>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        foreach (LocalizedText text in allTexts)
        {
            text.UpdateText();
        }
    }
}
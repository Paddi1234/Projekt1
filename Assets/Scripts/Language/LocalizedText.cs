using UnityEngine;
using TMPro;

public class LocalizedText : MonoBehaviour
{
    [Header("Text")]
    public string germanText;
    public string englishText;

    private TMP_Text textComponent;

    private void Awake()
    {
        // Sucht den TMP-Text auf diesem Objekt
        // oder bei einem Kind
        textComponent = GetComponent<TMP_Text>();

        if (textComponent == null)
        {
            textComponent = GetComponentInChildren<TMP_Text>(true);
        }
    }

    private void Start()
    {
        UpdateText();
    }

    public void UpdateText()
    {
        // Falls noch kein TMP_Text gefunden wurde
        if (textComponent == null)
        {
            textComponent = GetComponent<TMP_Text>();

            if (textComponent == null)
            {
                textComponent = GetComponentInChildren<TMP_Text>(true);
            }
        }

        // Kein Text vorhanden ? nichts machen
        if (textComponent == null)
        {
            Debug.LogWarning(
                "LocalizedText auf '" + gameObject.name +
                "' hat keinen TMP_Text gefunden."
            );
            return;
        }

        // Kein LanguageManager ? nichts machen
        if (LanguageManager.Instance == null)
        {
            Debug.LogWarning("LanguageManager wurde nicht gefunden.");
            return;
        }

        if (LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.German)
        {
            textComponent.text = germanText;
        }
        else
        {
            textComponent.text = englishText;
        }
    }
}
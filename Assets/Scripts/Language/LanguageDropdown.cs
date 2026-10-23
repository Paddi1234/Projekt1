using UnityEngine;
using TMPro;

public class LanguageDropdown : MonoBehaviour
{
    private TMP_Dropdown dropdown;

    private void Start()
    {
        dropdown = GetComponent<TMP_Dropdown>();

        dropdown.onValueChanged.AddListener(ChangeLanguage);

        // Aktuelle Sprache anzeigen
        if (LanguageManager.Instance.CurrentLanguage == LanguageManager.Language.German)
        {
            dropdown.value = 0;
        }
        else
        {
            dropdown.value = 1;
        }
    }

    private void ChangeLanguage(int value)
    {
        if (value == 0)
        {
            LanguageManager.Instance.SetLanguage(
                LanguageManager.Language.German
            );
        }
        else if (value == 1)
        {
            LanguageManager.Instance.SetLanguage(
                LanguageManager.Language.English
            );
        }
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("SceneLoader: Szenenname fehlt!");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "SceneLoader: Szene nicht gefunden oder nicht " +
                "in der Scene List registriert: " + sceneName
            );

            return;
        }

        // Sicherheit: Neue Szene nicht pausiert starten.
        Time.timeScale = 1f;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ResumeAudio();
        }

        SceneManager.LoadScene(sceneName);
    }
}

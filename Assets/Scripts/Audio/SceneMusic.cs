using UnityEngine;

public class SceneMusic : MonoBehaviour
{
    [Header("Scene Music")]
    public AudioClip music;


    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            if (music != null)
                AudioManager.Instance.PlayMusic(music);
            else
                AudioManager.Instance.StopMusic();
        }
    }
}

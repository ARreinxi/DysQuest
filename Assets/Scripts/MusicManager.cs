using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;
    public AudioSource bgmSource;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            if (bgmSource != null && !bgmSource.isPlaying)
                bgmSource.Play();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ToggleMusic()
    {
        if (bgmSource == null) return;

        if (bgmSource.isPlaying)
            bgmSource.Pause();
        else
            bgmSource.Play();
    }
}

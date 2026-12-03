using UnityEngine;

public class MainMusicManager : MonoBehaviour
{
    public static MainMusicManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        AudioSource source = GetComponent<AudioSource>();
        source.loop = true;
        source.Play();
    }
}
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BgmSoundManager : MonoBehaviour
{
    public static BgmSoundManager Instance;

    [Header("BGM")]
    [SerializeField] private AudioClip bgmClip;

    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;

    private AudioSource audioSource;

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
            return;
        }

        audioSource = GetComponent<AudioSource>();

        audioSource.clip = bgmClip;
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = volume;
    }

    private void Start()
    {
        int master = PlayerPrefs.GetInt("MasterVolume", 100);
        int bgm = PlayerPrefs.GetInt("BGMVolume", 100);

        float finalVolume = (master / 100f) * (bgm / 100f);

        SetVolume(finalVolume);

        if (bgmClip != null)
        {
            audioSource.Play();
        }
    }

    public void SetVolume(float value)
    {
        volume = Mathf.Clamp01(value);
        audioSource.volume = volume;
    }

    public float GetVolume()
    {
        return audioSource.volume;
    }

    public void StopBGM()
    {
        audioSource.Stop();
    }

    public void PlayBGM()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }

    public void SetMute(bool mute)
    {
        audioSource.mute = mute;
    }
}
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("BGM")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField][Range(0f, 1f)] private float bgmVolume = 0.5f;

    [Header("SFX")]
    [SerializeField] private AudioClip sfxCorrect;
    [SerializeField] private AudioClip sfxLast20Sec;
    [SerializeField] private AudioClip sfxStageClear;
    [SerializeField] private AudioClip sfxStageFail;
    [SerializeField] private AudioClip sfxWrong;
    [SerializeField] private AudioClip sfxCookingPot;
    [SerializeField] private AudioClip sfxSteam;
    [SerializeField][Range(0f, 1f)] private float sfxVolume = 1f;

    [Header("SFX Swoosh (8 variants)")]
    [SerializeField] private AudioClip[] sfxSwoosh = new AudioClip[8];

    private AudioSource bgmSource;
    private AudioSource sfxSource;
    private AudioSource last20SecSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource = gameObject.AddComponent<AudioSource>();
        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.volume = bgmVolume;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;

        last20SecSource = gameObject.AddComponent<AudioSource>();
        last20SecSource.loop = false;
        last20SecSource.playOnAwake = false;
        last20SecSource.volume = sfxVolume;

        // Start BGM immediately so it plays from the main menu onwards
        if (bgmClip != null)
        {
            bgmSource.clip = bgmClip;
            bgmSource.Play();
        }
    }

    public void PlayBGM()
    {
        if (bgmClip == null || bgmSource.isPlaying) return;
        bgmSource.clip = bgmClip;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public void PlayCorrect() => PlaySFX(sfxCorrect);
    public void PlayLast20Sec()
    {
        if (sfxLast20Sec == null) return;
        last20SecSource.clip = sfxLast20Sec;
        last20SecSource.Play();
    }

    public void StopLast20Sec()
    {
        if (last20SecSource.isPlaying)
            last20SecSource.Stop();
    }
    public void PlayStageClear() => PlaySFX(sfxStageClear);
    public void PlayStageFail() => PlaySFX(sfxStageFail);
    public void PlayWrong() => PlaySFX(sfxWrong);
    public void PlayCookingPot() => PlaySFX(sfxCookingPot);
    public void PlaySteam() => PlaySFX(sfxSteam);

    // Indices 0-1: text slide in/out
    public void PlaySwooshText()
    {
        if (sfxSwoosh == null || sfxSwoosh.Length < 2) return;
        PlaySFX(sfxSwoosh[Random.Range(0, 2)]);
    }

    // Index 2: conveyor belt
    public void PlaySwooshConveyor()
    {
        if (sfxSwoosh == null || sfxSwoosh.Length < 3) return;
        PlaySFX(sfxSwoosh[2]);
    }

    // Indices 3+: shader screen transitions
    public void PlaySwooshTransition()
    {
        if (sfxSwoosh == null || sfxSwoosh.Length < 4) return;
        PlaySFX(sfxSwoosh[Random.Range(3, sfxSwoosh.Length)]);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }
}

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
    public void PlayLast20Sec() => PlaySFX(sfxLast20Sec);
    public void PlayStageClear() => PlaySFX(sfxStageClear);
    public void PlayStageFail() => PlaySFX(sfxStageFail);
    public void PlayWrong() => PlaySFX(sfxWrong);
    public void PlayCookingPot() => PlaySFX(sfxCookingPot);
    public void PlaySteam() => PlaySFX(sfxSteam);

    public void PlaySwoosh()
    {
        if (sfxSwoosh == null || sfxSwoosh.Length == 0) return;
        int index = Random.Range(0, sfxSwoosh.Length);
        PlaySFX(sfxSwoosh[index]);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip, sfxVolume);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    // Nama file di Assets/Resources/Audio (harus sama persis, huruf besar-kecil)
    public const string Music   = "ECOHERO";
    public const string Click   = "button_SFX";
    public const string Correct = "sampahmasuk_SFX";
    public const string Fail    = "failed_SFX";
    public const string Finish  = "finish_SFX";

    public float MusicVolume { get; private set; } = 0.7f;
    public float SfxVolume { get; private set; } = 1f;

    AudioSource musicSource, sfxSource;

    // Dibuat otomatis saat game jalan, tidak perlu ditaruh di scene
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AutoCreate()
    {
        var go = new GameObject("AudioManager");
        DontDestroyOnLoad(go);
        Instance = go.AddComponent<AudioManager>();
    }

    void Awake()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        MusicVolume = PlayerPrefs.GetFloat("vol_music", 0.7f);
        SfxVolume = PlayerPrefs.GetFloat("vol_sfx", 1f);
        ApplyVolumes();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusic(Music);   // kalau sudah main, lanjut tanpa mulai ulang

        // Semua tombol di scene otomatis berbunyi klik
        var buttons = FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var b in buttons)
            b.onClick.AddListener(() => Sfx(Click));
    }

    public void PlayMusic(string clipName)
    {
        var clip = Resources.Load<AudioClip>("Audio/" + clipName);
        if (clip == null) { musicSource.Stop(); return; }
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public static void Sfx(string clipName)
    {
        if (Instance == null) return;
        var clip = Resources.Load<AudioClip>("Audio/" + clipName);
        if (clip != null) Instance.sfxSource.PlayOneShot(clip);
    }

    public void SetMusicVolume(float v)
    {
        MusicVolume = v;
        PlayerPrefs.SetFloat("vol_music", v);
        ApplyVolumes();
    }

    public void SetSfxVolume(float v)
    {
        SfxVolume = v;
        PlayerPrefs.SetFloat("vol_sfx", v);
        ApplyVolumes();
    }

    public void SaveVolumes() => PlayerPrefs.Save();

    void ApplyVolumes()
    {
        musicSource.volume = MusicVolume;
        sfxSource.volume = SfxVolume;
    }
}
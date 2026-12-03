using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-100)]
public sealed class AudioManager : MonoBehaviour
{
    private const float MusicGain = 0.8f;
    private const float EffectsGain = 0.3f;
    private const float RepeatInterval = 0.06f;
    private const string MusicKey = "Audio.MusicVolume";
    private const string EffectsKey = "Audio.EffectsVolume";

    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float effectsVolume = 0.85f;
    [SerializeField] private AudioClip music;
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip coin;
    [SerializeField] private AudioClip enemyDefeated;
    [SerializeField] private AudioClip lifeLost;
    [SerializeField] private AudioClip stageComplete;
    [SerializeField] private AudioClip gameOver;

    private AudioSource musicSource;
    private AudioSource jumpSource;
    private AudioSource coinSource;
    private AudioSource eventSource;
    private double lastJump = double.NegativeInfinity;
    private double lastCoin = double.NegativeInfinity;
    private double lastEvent = double.NegativeInfinity;

    public static AudioManager Current { get; private set; }

    public float MusicVolume
    {
        get => Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, musicVolume));
        set => SavedMusicVolume = value;
    }

    public float EffectsVolume
    {
        get => Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsKey, effectsVolume));
        set => SavedEffectsVolume = value;
    }

    internal static float SavedMusicVolume
    {
        get => Current != null ? Current.MusicVolume : Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 0.5f));
        set => SetVolume(MusicKey, value);
    }

    internal static float SavedEffectsVolume
    {
        get => Current != null ? Current.EffectsVolume : Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsKey, 0.85f));
        set => SetVolume(EffectsKey, value);
    }

    private static void SetVolume(string key, float value)
    {
        float clamped = Mathf.Clamp01(value);
        if (PlayerPrefs.GetFloat(key, -1f) == clamped) return;
        PlayerPrefs.SetFloat(key, clamped);
        Current?.ApplyVolumes();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCurrent()
    {
        Current = null;
    }

    private void Awake()
    {
        if (Current != null && Current.gameObject.scene == gameObject.scene)
        {
            enabled = false;
            return;
        }

        Current = this;
        musicSource = CreateSource();
        jumpSource = CreateSource();
        coinSource = CreateSource();
        eventSource = CreateSource();
        ApplyVolumes();
        musicSource.loop = true;
        musicSource.clip = music;
        if (music != null)
        {
            musicSource.Play();
        }
    }

    private void OnDestroy()
    {
        if (Current == this)
        {
            Current = null;
        }
    }

    internal void PlayJump() => Play(jumpSource, jump, ref lastJump);
    internal void PlayCoin() => Play(coinSource, coin, ref lastCoin);
    internal void PlayEnemyDefeated() => Play(eventSource, enemyDefeated, ref lastEvent);
    internal void PlayLifeLost() => Play(eventSource, lifeLost, ref lastEvent);

    internal void PlayResult(bool completed)
    {
        jumpSource.Stop();
        coinSource.Stop();
        eventSource.Stop();
        Play(eventSource, completed ? stageComplete : gameOver, ref lastEvent);
    }

    private AudioSource CreateSource()
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        return source;
    }

    private void ApplyVolumes()
    {
        musicSource.volume = MusicVolume * MusicGain;
        float volume = EffectsVolume * EffectsGain;
        jumpSource.volume = volume;
        coinSource.volume = volume;
        eventSource.volume = volume;
    }

    private static void Play(AudioSource source, AudioClip clip, ref double lastPlay)
    {
        if (clip == null)
        {
            return;
        }

        double now = AudioSettings.dspTime;
        if (source.isPlaying && source.clip == clip && now - lastPlay < RepeatInterval)
        {
            return;
        }

        lastPlay = now;
        source.clip = clip;
        source.Play();
    }
}

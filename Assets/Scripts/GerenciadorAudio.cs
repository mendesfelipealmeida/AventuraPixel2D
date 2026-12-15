using UnityEngine.Serialization;
using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-100)]
public sealed class GerenciadorAudio : MonoBehaviour
{
    private const float GanhoMusica = 0.8f;
    private const float GanhoEfeitos = 0.3f;
    private const float IntervaloRepeticao = 0.06f;
    private const string ChaveVolumeMusica = "Audio.MusicVolume";
    private const string ChaveVolumeEfeitos = "Audio.EffectsVolume";

    [FormerlySerializedAs("musicVolume")]
    [SerializeField, Range(0f, 1f)] private float volumeMusica = 0.5f;
    [FormerlySerializedAs("effectsVolume")]
    [SerializeField, Range(0f, 1f)] private float volumeEfeitos = 0.85f;
    [FormerlySerializedAs("music")]
    [SerializeField] private AudioClip musica;
    [FormerlySerializedAs("jump")]
    [SerializeField] private AudioClip pulo;
    [FormerlySerializedAs("coin")]
    [SerializeField] private AudioClip moeda;
    [FormerlySerializedAs("enemyDefeated")]
    [SerializeField] private AudioClip inimigoDerrotado;
    [FormerlySerializedAs("lifeLost")]
    [SerializeField] private AudioClip vidaPerdida;
    [FormerlySerializedAs("stageComplete")]
    [SerializeField] private AudioClip faseConcluida;
    [FormerlySerializedAs("gameOver")]
    [SerializeField] private AudioClip fimDeJogo;

    private AudioSource fonteMusica;
    private AudioSource fontePulo;
    private AudioSource fonteMoeda;
    private AudioSource fonteEventos;
    private double ultimoSomPulo = double.NegativeInfinity;
    private double ultimoSomMoeda = double.NegativeInfinity;
    private double ultimoSomEvento = double.NegativeInfinity;

    public static GerenciadorAudio Atual { get; private set; }

    public float VolumeMusica
    {
        get => Mathf.Clamp01(PlayerPrefs.GetFloat(ChaveVolumeMusica, volumeMusica));
        set => VolumeMusicaSalvo = value;
    }

    public float VolumeEfeitos
    {
        get => Mathf.Clamp01(PlayerPrefs.GetFloat(ChaveVolumeEfeitos, volumeEfeitos));
        set => VolumeEfeitosSalvo = value;
    }

    internal static float VolumeMusicaSalvo
    {
        get => Atual != null ? Atual.VolumeMusica : Mathf.Clamp01(PlayerPrefs.GetFloat(ChaveVolumeMusica, 0.5f));
        set => DefinirVolume(ChaveVolumeMusica, value);
    }

    internal static float VolumeEfeitosSalvo
    {
        get => Atual != null ? Atual.VolumeEfeitos : Mathf.Clamp01(PlayerPrefs.GetFloat(ChaveVolumeEfeitos, 0.85f));
        set => DefinirVolume(ChaveVolumeEfeitos, value);
    }

    private static void DefinirVolume(string chave, float valor)
    {
        float volumeLimitado = Mathf.Clamp01(valor);
        if (PlayerPrefs.GetFloat(chave, -1f) == volumeLimitado) return;
        PlayerPrefs.SetFloat(chave, volumeLimitado);
        Atual?.AplicarVolumes();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void LimparInstanciaAtual()
    {
        Atual = null;
    }

    private void Awake()
    {
        if (Atual != null && Atual.gameObject.scene == gameObject.scene)
        {
            enabled = false;
            return;
        }

        Atual = this;
        fonteMusica = CriarFonte();
        fontePulo = CriarFonte();
        fonteMoeda = CriarFonte();
        fonteEventos = CriarFonte();
        AplicarVolumes();
        fonteMusica.loop = true;
        fonteMusica.clip = musica;
        if (musica != null)
        {
            fonteMusica.Play();
        }
    }

    private void OnDestroy()
    {
        if (Atual == this)
        {
            Atual = null;
        }
    }

    internal void ReproduzirPulo() => Reproduzir(fontePulo, pulo, ref ultimoSomPulo);
    internal void ReproduzirMoeda() => Reproduzir(fonteMoeda, moeda, ref ultimoSomMoeda);
    internal void ReproduzirInimigoDerrotado() => Reproduzir(fonteEventos, inimigoDerrotado, ref ultimoSomEvento);
    internal void ReproduzirPerdaVida() => Reproduzir(fonteEventos, vidaPerdida, ref ultimoSomEvento);

    internal void ReproduzirResultado(bool concluido)
    {
        fontePulo.Stop();
        fonteMoeda.Stop();
        fonteEventos.Stop();
        Reproduzir(fonteEventos, concluido ? faseConcluida : fimDeJogo, ref ultimoSomEvento);
    }

    private AudioSource CriarFonte()
    {
        AudioSource fonte = gameObject.AddComponent<AudioSource>();
        fonte.playOnAwake = false;
        fonte.spatialBlend = 0f;
        return fonte;
    }

    private void AplicarVolumes()
    {
        fonteMusica.volume = VolumeMusica * GanhoMusica;
        float volume = VolumeEfeitos * GanhoEfeitos;
        fontePulo.volume = volume;
        fonteMoeda.volume = volume;
        fonteEventos.volume = volume;
    }

    private static void Reproduzir(AudioSource fonte, AudioClip clipe, ref double ultimaReproducao)
    {
        if (clipe == null)
        {
            return;
        }

        double instanteAtual = AudioSettings.dspTime;
        if (fonte.isPlaying && fonte.clip == clipe && instanteAtual - ultimaReproducao < IntervaloRepeticao)
        {
            return;
        }

        ultimaReproducao = instanteAtual;
        fonte.clip = clipe;
        fonte.Play();
    }
}

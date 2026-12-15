using System.Globalization;
using UnityEngine.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class ControladorFase : MonoBehaviour
{
    private const string CaminhoCena = "Assets/Scenes/Fase1_Floresta.unity";
    private const string CaminhoSelecao = "Assets/Scenes/CharacterSelection.unity";
    private const string CaminhoMenu = "Assets/Scenes/MainMenu.unity";
    private const int VidasIniciais = 3;
    private const int PontosPorMoeda = 100;
    private const int PontosPorInimigo = 200;
    private const float ImpulsoPisao = 5.8f;
    private const float ToleranciaPisao = 0.05f;
    private const float ProtecaoReaparecimento = 0.65f;

    private const float EspacoBotoesResultado = 62f;
    private static readonly CultureInfo CulturaDosPontos = CultureInfo.GetCultureInfo("pt-BR");
    private static readonly Rect BotaoAvancar = new Rect(28f, 119f, 364f, 48f);
    private static readonly Vector2 TamanhoPausa = new Vector2(460, 388);
    private static readonly Rect BotaoContinuar = new Rect(28, 108, 404, 48);
    private static readonly Rect BotaoReiniciar = new Rect(28, 170, 404, 48);
    private static readonly Rect BotaoConfiguracoes = new Rect(28, 232, 404, 48);
    private static readonly Rect BotaoMenuNaPausa = new Rect(28, 294, 404, 48);
    private static InicioTentativa? proximaTentativa;

    private enum EstadoTentativa { EmAndamento, Concluida, FimDeJogo }

    private readonly struct InicioTentativa
    {
        public readonly ControladorPersonagem Personagem;
        public readonly int Vidas;
        public readonly int Pontuacao;

        public InicioTentativa(ControladorPersonagem personagem, int vidas, int pontuacao)
        {
            Personagem = personagem;
            Vidas = vidas;
            Pontuacao = pontuacao;
        }
    }

    [FormerlySerializedAs("stageTitle")]
    [SerializeField] private string tituloFase = "Floresta Encantada";
    [FormerlySerializedAs("phaseNumber")]
    [SerializeField] private int numeroFase = 1;
    [FormerlySerializedAs("nextScenePath")]
    [SerializeField] private string caminhoProximaCena;
    [FormerlySerializedAs("victoryTitle")]
    [SerializeField] private string tituloVitoria;
    [FormerlySerializedAs("horizontalCameraBounds")]
    [SerializeField] private Vector2 limitesHorizontaisCamera = new Vector2(-9f, 51f);
    [FormerlySerializedAs("defaultPlayer")]
    [SerializeField] private ControladorPersonagem jogadorPadrao;
    [FormerlySerializedAs("spawnPoint")]
    [SerializeField] private Transform pontoInicial;
    [FormerlySerializedAs("followCamera")]
    [SerializeField] private Camera cameraSeguimento;
    [FormerlySerializedAs("finishZone")]
    [SerializeField] private BoxCollider2D zonaChegada;
    [FormerlySerializedAs("coins")]
    [SerializeField] private BoxCollider2D[] moedas = new BoxCollider2D[0];
    [FormerlySerializedAs("lavaZones")]
    [SerializeField] private BoxCollider2D[] zonasLava = new BoxCollider2D[0];

    private InicioTentativa inicioTentativa;
    private ControladorPersonagem jogador;
    private Rigidbody2D corpoJogador;
    private Collider2D colisorJogador;
    private Vector3 velocidadeCamera;
    private EstadoTentativa estado;
    private int vidas;
    private int moedasColetadas;
    private int inimigosDerrotados;
    private float fimProtecao;
    private float alturaAnteriorPes;
    private bool estavaCaindo;
    private bool saindoDaTela;
    private bool pausado;
    private bool exibindoConfiguracoes;
    private readonly ConfiguracaoAudio configuracaoAudio = new ConfiguracaoAudio();

    internal bool EmJogo => isActiveAndEnabled && estado == EstadoTentativa.EmAndamento && !pausado && !saindoDaTela;
    private int Pontuacao => inicioTentativa.Pontuacao + moedasColetadas * PontosPorMoeda + inimigosDerrotados * PontosPorInimigo;
    private bool PodeAvancar => estado == EstadoTentativa.Concluida && !string.IsNullOrEmpty(caminhoProximaCena);
    private bool Vitoria => estado == EstadoTentativa.Concluida && !string.IsNullOrEmpty(tituloVitoria);
    private float AlturaExtraResultado => Vitoria ? 2 * EspacoBotoesResultado : (PodeAvancar ? EspacoBotoesResultado : 0f);
    private Vector2 TamanhoResultado => new Vector2(420f, 260f + AlturaExtraResultado);
    private Rect BotaoJogarNovamente => new Rect(BotaoAvancar.x, BotaoAvancar.y + (PodeAvancar || Vitoria ? EspacoBotoesResultado : 0), BotaoAvancar.width, BotaoAvancar.height);
    private Rect BotaoEscolherPersonagem => new Rect(BotaoAvancar.x, BotaoJogarNovamente.y + EspacoBotoesResultado, BotaoAvancar.width, BotaoAvancar.height);
    private Rect BotaoMenuNaVitoria => new Rect(BotaoAvancar.x, BotaoEscolherPersonagem.y + EspacoBotoesResultado, BotaoAvancar.width, BotaoAvancar.height);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void LimparSelecao()
    {
        proximaTentativa = null;
        Time.timeScale = 1;
    }

    public static bool CarregarPara(ControladorPersonagem jogadorSelecionado)
    {
        return CarregarCena(CaminhoCena, new InicioTentativa(jogadorSelecionado, VidasIniciais, 0));
    }

    internal static bool AbrirSelecao() => CarregarCena(CaminhoSelecao);
    internal static bool AbrirMenu() => CarregarCena(CaminhoMenu);

    private static bool CarregarCena(string caminho, InicioTentativa? inicio = null)
    {
        int indiceCompilacao = SceneUtility.GetBuildIndexByScenePath(caminho);
        if (indiceCompilacao < 0)
        {
            Debug.LogError($"Adicione a cena {caminho} à lista de cenas do perfil de compilação.");
            return false;
        }

        proximaTentativa = inicio;
        Time.timeScale = 1;
        SceneManager.LoadScene(indiceCompilacao, LoadSceneMode.Single);
        return true;
    }

    private void Awake()
    {
        inicioTentativa = proximaTentativa ?? new InicioTentativa(jogadorPadrao, VidasIniciais, 0);
        proximaTentativa = null;
        if (inicioTentativa.Personagem == null)
        {
            inicioTentativa = new InicioTentativa(jogadorPadrao, inicioTentativa.Vidas, inicioTentativa.Pontuacao);
        }

        vidas = inicioTentativa.Vidas;
        if (inicioTentativa.Personagem == null || pontoInicial == null || cameraSeguimento == null || zonaChegada == null)
        {
            Debug.LogError($"Configure o personagem, o ponto inicial, a câmera e a chegada de {tituloFase}.", this);
            enabled = false;
            return;
        }

        jogador = Instantiate(inicioTentativa.Personagem, pontoInicial.position, pontoInicial.rotation, pontoInicial);
        jogador.name = inicioTentativa.Personagem.name;
        corpoJogador = jogador.GetComponent<Rigidbody2D>();
        colisorJogador = jogador.GetComponent<BoxCollider2D>();
        ReposicionarCamera();
    }

    private void OnDisable()
    {
        configuracaoAudio.ConcluirAjuste();
        if (pausado) Time.timeScale = 1;
    }

    private void FixedUpdate()
    {
        if (EmJogo)
        {
            alturaAnteriorPes = colisorJogador.bounds.min.y;
            estavaCaindo = corpoJogador.linearVelocity.y < 0f;
        }
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (saindoDaTela) return;
        bool clicou = mouse != null && mouse.leftButton.wasPressedThisFrame;
        if (estado == EstadoTentativa.EmAndamento)
        {
            AtualizarPausa(clicou);
            return;
        }

        if (!clicou)
        {
            return;
        }

        Vector2 ponteiro = PonteiroResultado();
        if (PodeAvancar && BotaoAvancar.Contains(ponteiro))
        {
            saindoDaTela = CarregarCena(caminhoProximaCena, new InicioTentativa(inicioTentativa.Personagem, vidas, Pontuacao));
        }
        else if (Vitoria && BotaoAvancar.Contains(ponteiro))
        {
            saindoDaTela = CarregarPara(inicioTentativa.Personagem);
        }
        else if (BotaoJogarNovamente.Contains(ponteiro))
        {
            saindoDaTela = CarregarCena(gameObject.scene.path, inicioTentativa);
        }
        else if (BotaoEscolherPersonagem.Contains(ponteiro))
        {
            saindoDaTela = AbrirSelecao();
        }
        else if (Vitoria && BotaoMenuNaVitoria.Contains(ponteiro))
        {
            saindoDaTela = AbrirMenu();
        }
    }

    private void AtualizarPausa(bool clicou)
    {
        Keyboard teclado = Keyboard.current;
        bool escapePressionado = teclado != null && teclado.escapeKey.wasPressedThisFrame;
        if (exibindoConfiguracoes)
        {
            Vector2 ponto = InterfacePixel.Ponteiro(ConfiguracaoAudio.Tamanho);
            configuracaoAudio.Atualizar(ponto);
            if (escapePressionado || (clicou && ConfiguracaoAudio.Voltar.Contains(ponto)))
            {
                configuracaoAudio.ConcluirAjuste();
                exibindoConfiguracoes = false;
            }
            return;
        }

        if (escapePressionado)
        {
            DefinirPausa(!pausado);
            return;
        }

        if (!pausado || !clicou) return;
        Vector2 ponteiro = InterfacePixel.Ponteiro(TamanhoPausa);
        if (BotaoContinuar.Contains(ponteiro)) DefinirPausa(false);
        else if (BotaoReiniciar.Contains(ponteiro)) saindoDaTela = CarregarCena(gameObject.scene.path, inicioTentativa);
        else if (BotaoConfiguracoes.Contains(ponteiro)) exibindoConfiguracoes = true;
        else if (BotaoMenuNaPausa.Contains(ponteiro)) saindoDaTela = AbrirMenu();
    }

    private void DefinirPausa(bool valor)
    {
        pausado = valor;
        Time.timeScale = valor ? 0 : 1;
        jogador.enabled = !valor;
    }

    private void LateUpdate()
    {
        if (!EmJogo)
        {
            return;
        }

        ColetarMoedas();
        if (JogadorToca(zonaChegada))
        {
            EncerrarTentativa(EstadoTentativa.Concluida);
            return;
        }

        if (corpoJogador.position.y < -7f || TocaLava())
        {
            PerderVida();
            return;
        }

        cameraSeguimento.transform.position = Vector3.SmoothDamp(
            cameraSeguimento.transform.position, AlvoCamera(), ref velocidadeCamera, 0.17f);
    }

    private void ColetarMoedas()
    {
        foreach (BoxCollider2D moeda in moedas)
        {
            if (moeda != null && moeda.isActiveAndEnabled && JogadorToca(moeda))
            {
                moeda.gameObject.SetActive(false);
                moedasColetadas++;
                GerenciadorAudio.Atual?.ReproduzirMoeda();
                if (moeda.TryGetComponent(out MoedaColetavel visuais))
                {
                    StartCoroutine(visuais.ExibirColeta());
                }
            }
        }
    }

    private bool JogadorToca(Collider2D zona)
    {
        ColliderDistance2D contato = zona.Distance(colisorJogador);
        return contato.isValid && contato.distance <= 0f;
    }

    private bool TocaLava()
    {
        foreach (BoxCollider2D zona in zonasLava)
        {
            if (zona != null && zona.isActiveAndEnabled && JogadorToca(zona))
            {
                return true;
            }
        }

        return false;
    }

    internal void TratarContatoInimigo(InimigoPatrulha inimigo, Collider2D outro)
    {
        if (!EmJogo || outro != colisorJogador || !inimigo.PodeCausarDano || Time.time < fimProtecao)
        {
            return;
        }

        Vector2 velocidade = corpoJogador.linearVelocity;
        float topoInimigo = inimigo.Topo;
        bool descendo = velocidade.y < 0f || (velocidade.y == 0f && estavaCaindo);
        bool cruzouTopo = alturaAnteriorPes >= topoInimigo - ToleranciaPisao
            && colisorJogador.bounds.min.y <= topoInimigo + ToleranciaPisao;
        if (descendo && cruzouTopo && colisorJogador.bounds.center.y > topoInimigo)
        {
            inimigo.Derrotar();
            inimigosDerrotados++;
            corpoJogador.linearVelocity = new Vector2(velocidade.x, ImpulsoPisao);
            GerenciadorAudio.Atual?.ReproduzirInimigoDerrotado();
            return;
        }

        PerderVida();
    }

    private void PerderVida()
    {
        vidas--;
        if (vidas == 0)
        {
            EncerrarTentativa(EstadoTentativa.FimDeJogo);
            return;
        }

        GerenciadorAudio.Atual?.ReproduzirPerdaVida();
        fimProtecao = Time.time + ProtecaoReaparecimento;
        jogador.ReporAposPerdaDeVida();
        corpoJogador.position = pontoInicial.position;
        PararCorpoJogador();
        ReposicionarCamera();
    }

    private void EncerrarTentativa(EstadoTentativa resultado)
    {
        estado = resultado;
        jogador.SairDaEscada();
        jogador.enabled = false;
        PararCorpoJogador();
        corpoJogador.constraints = RigidbodyConstraints2D.FreezeAll;
        GerenciadorAudio.Atual?.ReproduzirResultado(resultado == EstadoTentativa.Concluida);
    }

    private void PararCorpoJogador()
    {
        corpoJogador.linearVelocity = Vector2.zero;
        corpoJogador.angularVelocity = 0f;
    }

    private void ReposicionarCamera()
    {
        velocidadeCamera = Vector3.zero;
        cameraSeguimento.transform.position = AlvoCamera();
    }

    private Vector3 AlvoCamera()
    {
        float meiaLargura = cameraSeguimento.orthographicSize * cameraSeguimento.aspect;
        float coordenadaX = Mathf.Clamp(corpoJogador.position.x + 2f, limitesHorizontaisCamera.x + meiaLargura, limitesHorizontaisCamera.y - meiaLargura);
        float coordenadaY = Mathf.Max(1.1f, corpoJogador.position.y + 1.65f);
        return new Vector3(coordenadaX, coordenadaY, cameraSeguimento.transform.position.z);
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || saindoDaTela) return;
        if (estado != EstadoTentativa.EmAndamento)
        {
            DesenharResultado();
            return;
        }

        DesenharHud();
        if (!pausado) return;
        InterfacePixel.Escurecer();
        if (exibindoConfiguracoes)
        {
            configuracaoAudio.Desenhar();
            return;
        }

        Matrix4x4 anterior = InterfacePixel.Iniciar(TamanhoPausa);
        Vector2 ponteiro = InterfacePixel.Ponteiro(TamanhoPausa);
        InterfacePixel.Moldura(new Rect(Vector2.zero, TamanhoPausa), InterfacePixel.Menta);
        InterfacePixel.Rotulo(new Rect(28, 25, 404, 44), "Pausa", 34, InterfacePixel.Tinta, true);
        InterfacePixel.Rotulo(new Rect(28, 70, 404, 25), tituloFase, 17, InterfacePixel.Suave);
        InterfacePixel.Botao(BotaoContinuar, "Continuar", ponteiro, true);
        InterfacePixel.Botao(BotaoReiniciar, "Reiniciar fase", ponteiro);
        InterfacePixel.Botao(BotaoConfiguracoes, "Configura\u00e7\u00f5es", ponteiro);
        InterfacePixel.Botao(BotaoMenuNaPausa, "Menu principal", ponteiro);
        GUI.matrix = anterior;
    }

    private void DesenharHud()
    {
        const float largura = 354f;
        float escala = Mathf.Min(1.25f, Mathf.Min((Screen.width - 24f) / largura, Screen.height / 470f));
        Matrix4x4 anterior = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3(12, 12, 0), Quaternion.identity, new Vector3(escala, escala, 1));
        InterfacePixel.Moldura(new Rect(0, 0, largura, 96), InterfacePixel.Menta);
        InterfacePixel.Rotulo(new Rect(12, 7, largura - 24, 29), tituloFase, 21, InterfacePixel.Tinta, true);
        DesenharIndicador(new Rect(10, 40, 112, 46), "Moedas", $"{moedasColetadas}/{moedas.Length}", InterfacePixel.Dourado);
        DesenharIndicador(new Rect(128, 40, 124, 46), "Pontos", Pontuacao.ToString("N0", CulturaDosPontos), InterfacePixel.Menta);
        DesenharIndicador(new Rect(258, 40, 86, 46), "Vidas", vidas.ToString(), new Color32(250, 143, 141, 255));
        GUI.matrix = anterior;
    }

    private static void DesenharIndicador(Rect retangulo, string rotulo, string valor, Color destaque)
    {
        InterfacePixel.Preencher(retangulo, InterfacePixel.Noite);
        InterfacePixel.Preencher(new Rect(retangulo.x, retangulo.y, 3, retangulo.height), destaque);
        InterfacePixel.Rotulo(new Rect(retangulo.x + 10, retangulo.y + 1, retangulo.width - 16, 18), rotulo, 13, destaque, true);
        InterfacePixel.Rotulo(new Rect(retangulo.x + 10, retangulo.y + 18, retangulo.width - 16, 25), valor, 22, InterfacePixel.Tinta, true);
    }

    private void DesenharResultado()
    {
        InterfacePixel.Escurecer();
        Matrix4x4 anterior = InterfacePixel.Iniciar(TamanhoResultado);
        Color destaque = estado == EstadoTentativa.FimDeJogo ? new Color32(250, 143, 141, 255) : InterfacePixel.Dourado;
        InterfacePixel.Moldura(new Rect(Vector2.zero, TamanhoResultado), destaque);
        string titulo = estado == EstadoTentativa.FimDeJogo ? "Game Over" : Vitoria ? tituloVitoria : $"Fase {numeroFase} conclu\u00edda!";
        InterfacePixel.Rotulo(new Rect(20, 23, 380, 42), titulo, 30, InterfacePixel.Tinta, true, TextAnchor.MiddleCenter);
        string resumo = $"Moedas {moedasColetadas}/{moedas.Length}     \u2022     Pontos {Pontuacao}";
        if (Vitoria) resumo += $"     \u2022     Vidas {vidas}";
        InterfacePixel.Rotulo(new Rect(20, 69, 380, 28), resumo, 17, InterfacePixel.Suave, alinhamento: TextAnchor.MiddleCenter);

        Vector2 ponteiro = PonteiroResultado();
        if (PodeAvancar || Vitoria)
            InterfacePixel.Botao(BotaoAvancar, Vitoria ? "Nova campanha" : "Pr\u00f3xima fase", ponteiro, true);
        InterfacePixel.Botao(BotaoJogarNovamente, "Jogar novamente", ponteiro, !PodeAvancar && !Vitoria);
        InterfacePixel.Botao(BotaoEscolherPersonagem, "Escolher personagem", ponteiro);
        if (Vitoria) InterfacePixel.Botao(BotaoMenuNaVitoria, "Menu principal", ponteiro);
        GUI.matrix = anterior;
    }

    private Vector2 PonteiroResultado() => InterfacePixel.Ponteiro(TamanhoResultado);
}

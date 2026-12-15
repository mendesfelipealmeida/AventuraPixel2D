using UnityEngine.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public sealed class MenuPrincipal : MonoBehaviour
{
    private const string ChaveNomeAluno = "Credits.StudentName";
    private static readonly Vector2 TamanhoInicio = new Vector2(960, 540);
    private static readonly Vector2 TamanhoPagina = new Vector2(700, 506);
    private static readonly Rect BotaoVoltar = new Rect(26, 432, 648, 48);
    private static readonly string[] Acoes = { "Jogar", "Como jogar", "Configurações", "Créditos", "Sair" };

    [FormerlySerializedAs("background")]
    [SerializeField] private Texture2D fundo;
    [SerializeField] private Sprite fox;
    [SerializeField] private Sprite luna;
    [FormerlySerializedAs("studentName")]
    [SerializeField] private string nomeAluno;

    private readonly ConfiguracaoAudio configuracaoAudio = new ConfiguracaoAudio();
    private enum Pagina { Inicio, Instrucoes, Configuracoes, Creditos }
    private Pagina pagina;
    private bool saindo;

    private void Awake()
    {
        Time.timeScale = 1;
        nomeAluno = PlayerPrefs.GetString(ChaveNomeAluno, nomeAluno ?? string.Empty);
    }

    private void OnDisable()
    {
        configuracaoAudio.ConcluirAjuste();
        if (pagina == Pagina.Creditos) PlayerPrefs.Save();
    }

    private static Rect BotaoAcao(int indiceAcao) => new Rect(44, 204 + indiceAcao * 55, 342, 43);

    private void Update()
    {
        if (saindo) return;
        Keyboard teclado = Keyboard.current;
        Mouse mouse = Mouse.current;
        bool pressionado = mouse != null && mouse.leftButton.wasPressedThisFrame;

        if (pagina == Pagina.Configuracoes)
        {
            Vector2 ponto = InterfacePixel.Ponteiro(ConfiguracaoAudio.Tamanho);
            configuracaoAudio.Atualizar(ponto);
            if ((teclado != null && teclado.escapeKey.wasPressedThisFrame)
                || (pressionado && ConfiguracaoAudio.Voltar.Contains(ponto))) VoltarAoInicio();
            return;
        }

        if (pagina != Pagina.Inicio)
        {
            if ((teclado != null && teclado.escapeKey.wasPressedThisFrame)
                || (pressionado && BotaoVoltar.Contains(InterfacePixel.Ponteiro(TamanhoPagina)))) VoltarAoInicio();
            return;
        }

        if (teclado != null && teclado.enterKey.wasPressedThisFrame)
        {
            saindo = ControladorFase.AbrirSelecao();
            return;
        }

        if (!pressionado) return;
        Vector2 ponteiro = InterfacePixel.Ponteiro(TamanhoInicio);
        for (int indice = 0; indice < Acoes.Length; indice++)
        {
            if (!BotaoAcao(indice).Contains(ponteiro)) continue;
            switch (indice)
            {
                case 0: saindo = ControladorFase.AbrirSelecao(); break;
                case 1: pagina = Pagina.Instrucoes; break;
                case 2: pagina = Pagina.Configuracoes; break;
                case 3: pagina = Pagina.Creditos; break;
                case 4: Sair(); break;
            }
            break;
        }
    }

    private void VoltarAoInicio()
    {
        configuracaoAudio.ConcluirAjuste();
        if (pagina == Pagina.Creditos) PlayerPrefs.Save();
        pagina = Pagina.Inicio;
    }

    private static void Sair()
    {
        PlayerPrefs.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void OnGUI()
    {
        if (saindo || (Event.current.type != EventType.Repaint && pagina != Pagina.Creditos)) return;
        DesenharFundo();
        if (pagina == Pagina.Inicio)
        {
            DesenharInicio();
            return;
        }

        InterfacePixel.Escurecer();
        if (pagina == Pagina.Configuracoes)
        {
            configuracaoAudio.Desenhar();
            return;
        }

        Matrix4x4 anterior = InterfacePixel.Iniciar(TamanhoPagina);
        InterfacePixel.Moldura(new Rect(Vector2.zero, TamanhoPagina), InterfacePixel.Dourado);
        if (pagina == Pagina.Instrucoes) DesenharInstrucoes();
        else DesenharCreditos();
        InterfacePixel.Botao(BotaoVoltar, "Voltar", InterfacePixel.Ponteiro(TamanhoPagina));
        GUI.matrix = anterior;
    }

    private void DesenharFundo()
    {
        Rect areaVisivel = new Rect(0, 0, Screen.width, Screen.height);
        InterfacePixel.Preencher(areaVisivel, InterfacePixel.Noite);
        if (fundo == null) return;
        float ampliacao = 1.14f * Mathf.Max(Screen.width / (float)fundo.width, Screen.height / (float)fundo.height);
        var tamanho = new Vector2(fundo.width, fundo.height) * ampliacao;
        float tempo = Time.unscaledTime;
        var deslocamento = new Vector2(Mathf.Sin(tempo * .24f) * Screen.width * .041f,
            Mathf.Sin(tempo * .31f) * Screen.height * .025f);
        GUI.DrawTexture(new Rect(areaVisivel.center - tamanho * .5f + deslocamento, tamanho), fundo);
        InterfacePixel.Preencher(areaVisivel, new Color32(12, 22, 39, 102));
    }

    private void DesenharInicio()
    {
        Matrix4x4 anterior = InterfacePixel.Iniciar(TamanhoInicio);
        InterfacePixel.Moldura(new Rect(18, 18, 394, 504), InterfacePixel.Dourado);
        InterfacePixel.Rotulo(new Rect(44, 40, 340, 54), "Aventura", 48, InterfacePixel.Tinta, true);
        InterfacePixel.Rotulo(new Rect(44, 92, 340, 68), "Pixel 2D", 57, InterfacePixel.Dourado, true);
        InterfacePixel.Preencher(new Rect(44, 170, 274, 2), InterfacePixel.Menta);
        for (int indice = 0; indice < 3; indice++)
            InterfacePixel.Preencher(new Rect(326 + 13 * indice, 168, 7, 7), indice == 0 ? InterfacePixel.Dourado : InterfacePixel.Menta);

        float tempo = Time.unscaledTime;
        for (int indice = 0; indice < 23; indice++)
        {
            float coordenadaX = 435 + Mathf.Repeat(indice * 83 + tempo * (6 + indice % 4), 487);
            float coordenadaY = 42 + Mathf.Repeat(indice * 39 - tempo * (7 + indice % 5), 440);
            int tamanho = 2 + indice % 3;
            var brilho = new Color32(252, 213, 113, (byte)(100 + 80 * (.5f + .5f * Mathf.Sin(tempo * 2 + indice))));
            InterfacePixel.Preencher(new Rect(Mathf.Floor(coordenadaX), Mathf.Floor(coordenadaY), tamanho, tamanho), brilho);
        }

        InterfacePixel.DesenharSprite(new Rect(478, 165, 245, 320), fox);
        InterfacePixel.DesenharSprite(new Rect(691, 191, 221, 287), luna);
        Vector2 ponteiro = InterfacePixel.Ponteiro(TamanhoInicio);
        for (int indice = 0; indice < Acoes.Length; indice++) InterfacePixel.Botao(BotaoAcao(indice), Acoes[indice], ponteiro, indice == 0);
        GUI.matrix = anterior;
    }

    private static void DesenharInstrucoes()
    {
        InterfacePixel.Rotulo(new Rect(26, 18, 650, 48), "Como jogar", 32, InterfacePixel.Tinta, true);
        InterfacePixel.Rotulo(new Rect(28, 73, 642, 24), "A chama dos portais", 18, InterfacePixel.Dourado, true);
        InterfacePixel.Rotulo(new Rect(28, 100, 642, 24), "A chama que iluminava o vale desapareceu. Fox e Luna seguem", 16, InterfacePixel.Tinta);
        InterfacePixel.Rotulo(new Rect(28, 122, 642, 24), "os portais da floresta à fortaleza para trazê-la de volta.", 16, InterfacePixel.Tinta);
        DesenharInstrucao(157, "A / D ou ← / → • Shift", "Ande com A/D ou as setas. Segure Shift para correr.");
        DesenharInstrucao(210, "Espaço • pulo duplo", "Pule e aperte Espaço outra vez no ar para dar o segundo pulo.");
        DesenharInstrucao(263, "W / S ou ↑ / ↓ • escadas", "Segure W/↑ da base ao patamar. Use S/↓ junto à escada para descer.");
        DesenharInstrucao(316, "Moedas e combate", "Moeda: +100. Pisão em inimigo: +200. Contato lateral custa uma vida.");
        DesenharInstrucao(369, "Chegada e pausa", "Passe pelos portais para avançar. Esc abre a pausa.");
    }

    private static void DesenharInstrucao(int coordenadaY, string nome, string descricao)
    {
        InterfacePixel.Rotulo(new Rect(28, coordenadaY, 642, 24), nome, 19, InterfacePixel.Menta, true);
        InterfacePixel.Rotulo(new Rect(28, coordenadaY + 25, 642, 25), descricao, 16, InterfacePixel.Tinta);
    }

    private void DesenharCreditos()
    {
        InterfacePixel.Rotulo(new Rect(26, 18, 650, 48), "Créditos", 32, InterfacePixel.Tinta, true);
        InterfacePixel.Rotulo(new Rect(28, 75, 642, 32), "Aventura Pixel 2D", 24, InterfacePixel.Dourado, true);
        InterfacePixel.Rotulo(new Rect(28, 119, 642, 29), "Felipe Mendes de Almeida", 20, InterfacePixel.Menta, true);
        InterfacePixel.Rotulo(new Rect(28, 171, 642, 27), "Desenvolvido com Unity 6.6 e C Sharp", 19, InterfacePixel.Tinta, true);
        InterfacePixel.Rotulo(new Rect(28, 218, 642, 26), "Visual Studio Code • ChatGPT (OpenAI)", 18, InterfacePixel.Tinta);
        InterfacePixel.Rotulo(new Rect(28, 269, 642, 26), "Ilustrações, animações, música e efeitos originais do projeto.", 16, InterfacePixel.Suave);
        InterfacePixel.Rotulo(new Rect(28, 322, 642, 27), "Nome para identificação local da entrega", 17, InterfacePixel.Menta, true);
        string nomeEditado = GUI.TextField(new Rect(28, 354, 644, 33), nomeAluno, 80);
        if (nomeEditado != nomeAluno)
        {
            nomeAluno = nomeEditado;
            PlayerPrefs.SetString(ChaveNomeAluno, nomeEditado);
        }
    }
}

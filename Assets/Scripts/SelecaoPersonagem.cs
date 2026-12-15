using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
public sealed class SelecaoPersonagem : MonoBehaviour
{
    [FormerlySerializedAs("foxPrefab")]
    [FormerlySerializedAs("marioPrefab")]
    [SerializeField] private ControladorPersonagem prefabFox;
    [FormerlySerializedAs("lunaPrefab")]
    [FormerlySerializedAs("luigiPrefab")]
    [SerializeField] private ControladorPersonagem prefabLuna;

    private static readonly Vector2 TamanhoMenu = new Vector2(640, 472);
    private static readonly Rect FichaFox = new Rect(32, 100, 278, 192);
    private static readonly Rect FichaLuna = new Rect(330, 100, 278, 192);
    private static readonly Rect BotaoIniciar = new Rect(32, 315, 576, 50);
    private static readonly Rect BotaoMenu = new Rect(32, 407, 576, 43);
    private static readonly Color CorFox = new Color32(255, 168, 94, 255);
    private static readonly Color CorLuna = new Color32(161, 216, 252, 255);

    private Sprite retratoFox;
    private Sprite retratoLuna;
    private bool lunaSelecionada;
    private bool iniciada;
    private bool configurada;

    private void Awake()
    {
        configurada = prefabFox != null && prefabLuna != null;
        retratoFox = prefabFox != null ? prefabFox.GetComponentInChildren<SpriteRenderer>(true)?.sprite : null;
        retratoLuna = prefabLuna != null ? prefabLuna.GetComponentInChildren<SpriteRenderer>(true)?.sprite : null;
        if (!configurada)
        {
            Debug.LogError("Vincule os dois prefabs no componente SelecaoPersonagem.", this);
        }
    }

    private void Update()
    {
        if (iniciada)
        {
            return;
        }

        Keyboard teclado = Keyboard.current;
        if (teclado != null)
        {
            if (teclado.escapeKey.wasPressedThisFrame)
            {
                iniciada = ControladorFase.AbrirMenu();
                return;
            }

            if (teclado.aKey.wasPressedThisFrame || teclado.leftArrowKey.wasPressedThisFrame)
            {
                lunaSelecionada = false;
            }

            if (teclado.dKey.wasPressedThisFrame || teclado.rightArrowKey.wasPressedThisFrame)
            {
                lunaSelecionada = true;
            }

            if (teclado.enterKey.wasPressedThisFrame || teclado.numpadEnterKey.wasPressedThisFrame)
            {
                IniciarFase();
                return;
            }
        }

        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Vector2 ponteiro = InterfacePixel.Ponteiro(TamanhoMenu);
        if (FichaFox.Contains(ponteiro))
        {
            lunaSelecionada = false;
        }
        else if (FichaLuna.Contains(ponteiro))
        {
            lunaSelecionada = true;
        }
        else if (BotaoIniciar.Contains(ponteiro))
        {
            IniciarFase();
        }
        else if (BotaoMenu.Contains(ponteiro))
        {
            iniciada = ControladorFase.AbrirMenu();
        }
    }

    private void IniciarFase()
    {
        if (iniciada || !configurada)
        {
            return;
        }

        ControladorPersonagem prefabEscolhido = lunaSelecionada ? prefabLuna : prefabFox;
        iniciada = ControladorFase.CarregarPara(prefabEscolhido);
    }

    private void OnGUI()
    {
        if (iniciada || Event.current.type != EventType.Repaint) return;
        InterfacePixel.Preencher(new Rect(0, 0, Screen.width, Screen.height), InterfacePixel.Noite);
        Matrix4x4 anterior = InterfacePixel.Iniciar(TamanhoMenu);
        InterfacePixel.Moldura(new Rect(Vector2.zero, TamanhoMenu), InterfacePixel.Dourado);
        InterfacePixel.Rotulo(new Rect(32, 25, 576, 55), "Escolha seu personagem", 34, InterfacePixel.Tinta, true);
        Vector2 ponteiro = InterfacePixel.Ponteiro(TamanhoMenu);
        DesenharFicha(FichaFox, "Fox", retratoFox, CorFox, !lunaSelecionada, ponteiro);
        DesenharFicha(FichaLuna, "Luna", retratoLuna, CorLuna, lunaSelecionada, ponteiro);
        InterfacePixel.Botao(BotaoIniciar, configurada ? "Iniciar fase" : "Sele\u00e7\u00e3o indispon\u00edvel", ponteiro, configurada);
        InterfacePixel.Rotulo(new Rect(32, 372, 576, 29), "\u2190 / \u2192 ou A / D para escolher  \u2022  Enter para iniciar",
            16, InterfacePixel.Suave, alinhamento: TextAnchor.MiddleCenter);
        InterfacePixel.Botao(BotaoMenu, "Menu principal", ponteiro);
        GUI.matrix = anterior;
    }

    private static void DesenharFicha(Rect retangulo, string nome, Sprite retrato, Color destaque, bool selecionado, Vector2 ponteiro)
    {
        Color contorno = selecionado ? destaque : InterfacePixel.Realce;
        InterfacePixel.Preencher(retangulo, contorno);
        InterfacePixel.Preencher(new Rect(retangulo.x + 2, retangulo.y + 2, retangulo.width - 4, retangulo.height - 4),
            retangulo.Contains(ponteiro) ? InterfacePixel.Realce : InterfacePixel.Bloco);
        InterfacePixel.Preencher(new Rect(retangulo.center.x - 45, retangulo.y + 15, 90, 94), InterfacePixel.Painel);
        InterfacePixel.DesenharSprite(new Rect(retangulo.x + 21, retangulo.y + 5, retangulo.width - 42, 107), retrato);
        InterfacePixel.Rotulo(new Rect(retangulo.x, retangulo.y + 111, retangulo.width, 40), nome,
            26, destaque, true, TextAnchor.MiddleCenter);
        if (selecionado)
            InterfacePixel.Rotulo(new Rect(retangulo.x, retangulo.y + 151, retangulo.width, 25), "Selecionado",
                15, InterfacePixel.Tinta, alinhamento: TextAnchor.MiddleCenter);
    }
}

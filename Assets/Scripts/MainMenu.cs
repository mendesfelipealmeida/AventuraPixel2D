using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public sealed class MainMenu : MonoBehaviour
{
    private const string StudentKey = "Credits.StudentName";
    private static readonly Vector2 HomeSize = new Vector2(960, 540);
    private static readonly Vector2 PageSize = new Vector2(700, 506);
    private static readonly Rect PageBack = new Rect(26, 432, 648, 48);
    private static readonly string[] Actions = { "Jogar", "Como jogar", "Configurações", "Créditos", "Sair" };

    [SerializeField] private Texture2D background;
    [SerializeField] private Sprite fox;
    [SerializeField] private Sprite luna;
    [SerializeField] private string studentName;

    private readonly AudioOptions options = new AudioOptions();
    private enum Page { Home, Instructions, Settings, Credits }
    private Page page;
    private bool leaving;

    private void Awake()
    {
        Time.timeScale = 1;
        studentName = PlayerPrefs.GetString(StudentKey, studentName ?? string.Empty);
    }

    private void OnDisable()
    {
        options.Finish();
        if (page == Page.Credits) PlayerPrefs.Save();
    }

    private static Rect Action(int index) => new Rect(44, 204 + index * 55, 342, 43);

    private void Update()
    {
        if (leaving) return;
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        bool pressed = mouse != null && mouse.leftButton.wasPressedThisFrame;

        if (page == Page.Settings)
        {
            Vector2 point = PixelUi.Pointer(AudioOptions.Size);
            options.Update(point);
            if ((keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                || (pressed && AudioOptions.Back.Contains(point))) ReturnHome();
            return;
        }

        if (page != Page.Home)
        {
            if ((keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                || (pressed && PageBack.Contains(PixelUi.Pointer(PageSize)))) ReturnHome();
            return;
        }

        if (keyboard != null && keyboard.enterKey.wasPressedThisFrame)
        {
            leaving = ForestLevel.OpenSelection();
            return;
        }

        if (!pressed) return;
        Vector2 pointer = PixelUi.Pointer(HomeSize);
        for (int i = 0; i < Actions.Length; i++)
        {
            if (!Action(i).Contains(pointer)) continue;
            switch (i)
            {
                case 0: leaving = ForestLevel.OpenSelection(); break;
                case 1: page = Page.Instructions; break;
                case 2: page = Page.Settings; break;
                case 3: page = Page.Credits; break;
                case 4: Quit(); break;
            }
            break;
        }
    }

    private void ReturnHome()
    {
        options.Finish();
        if (page == Page.Credits) PlayerPrefs.Save();
        page = Page.Home;
    }

    private static void Quit()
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
        if (leaving || (Event.current.type != EventType.Repaint && page != Page.Credits)) return;
        DrawBackground();
        if (page == Page.Home)
        {
            DrawHome();
            return;
        }

        PixelUi.Shade();
        if (page == Page.Settings)
        {
            options.Draw();
            return;
        }

        Matrix4x4 old = PixelUi.Begin(PageSize);
        PixelUi.Frame(new Rect(Vector2.zero, PageSize), PixelUi.Gold);
        if (page == Page.Instructions) DrawInstructions();
        else DrawCredits();
        PixelUi.Button(PageBack, "Voltar", PixelUi.Pointer(PageSize));
        GUI.matrix = old;
    }

    private void DrawBackground()
    {
        Rect viewport = new Rect(0, 0, Screen.width, Screen.height);
        PixelUi.Fill(viewport, PixelUi.Night);
        if (background == null) return;
        float zoom = 1.14f * Mathf.Max(Screen.width / (float)background.width, Screen.height / (float)background.height);
        var size = new Vector2(background.width, background.height) * zoom;
        float time = Time.unscaledTime;
        var drift = new Vector2(Mathf.Sin(time * .24f) * Screen.width * .041f,
            Mathf.Sin(time * .31f) * Screen.height * .025f);
        GUI.DrawTexture(new Rect(viewport.center - size * .5f + drift, size), background);
        PixelUi.Fill(viewport, new Color32(12, 22, 39, 102));
    }

    private void DrawHome()
    {
        Matrix4x4 old = PixelUi.Begin(HomeSize);
        PixelUi.Frame(new Rect(18, 18, 394, 504), PixelUi.Gold);
        PixelUi.Label(new Rect(44, 40, 340, 54), "Aventura", 48, PixelUi.Ink, true);
        PixelUi.Label(new Rect(44, 92, 340, 68), "Pixel 2D", 57, PixelUi.Gold, true);
        PixelUi.Fill(new Rect(44, 170, 274, 2), PixelUi.Mint);
        for (int i = 0; i < 3; i++)
            PixelUi.Fill(new Rect(326 + 13 * i, 168, 7, 7), i == 0 ? PixelUi.Gold : PixelUi.Mint);

        float time = Time.unscaledTime;
        for (int i = 0; i < 23; i++)
        {
            float x = 435 + Mathf.Repeat(i * 83 + time * (6 + i % 4), 487);
            float y = 42 + Mathf.Repeat(i * 39 - time * (7 + i % 5), 440);
            int size = 2 + i % 3;
            var glow = new Color32(252, 213, 113, (byte)(100 + 80 * (.5f + .5f * Mathf.Sin(time * 2 + i))));
            PixelUi.Fill(new Rect(Mathf.Floor(x), Mathf.Floor(y), size, size), glow);
        }

        PixelUi.Sprite(new Rect(478, 165, 245, 320), fox);
        PixelUi.Sprite(new Rect(691, 191, 221, 287), luna);
        Vector2 pointer = PixelUi.Pointer(HomeSize);
        for (int i = 0; i < Actions.Length; i++) PixelUi.Button(Action(i), Actions[i], pointer, i == 0);
        GUI.matrix = old;
    }

    private static void DrawInstructions()
    {
        PixelUi.Label(new Rect(26, 18, 650, 48), "Como jogar", 32, PixelUi.Ink, true);
        Instruction(86, "A / D ou ← / →", "Mover o personagem.");
        Instruction(150, "Espaço • pulo duplo", "Aperte Espaço para pular. Aperte de novo no ar para dar o segundo pulo.");
        Instruction(214, "Moedas", "Cada moeda coletada vale 100 pontos.");
        Instruction(278, "Combate", "Pise nos inimigos para ganhar 200 pontos. O contato lateral custa uma vida.");
        Instruction(342, "Objetivo", "Chegue aos portais e conclua as três fases. Esc abre a pausa.");
    }

    private static void Instruction(int y, string name, string detail)
    {
        PixelUi.Label(new Rect(28, y, 642, 24), name, 19, PixelUi.Mint, true);
        PixelUi.Label(new Rect(28, y + 25, 642, 25), detail, 16, PixelUi.Ink);
    }

    private void DrawCredits()
    {
        PixelUi.Label(new Rect(26, 18, 650, 48), "Créditos", 32, PixelUi.Ink, true);
        PixelUi.Label(new Rect(28, 75, 642, 32), "Aventura Pixel 2D", 24, PixelUi.Gold, true);
        PixelUi.Label(new Rect(28, 119, 642, 27), "Nome do aluno", 17, PixelUi.Mint, true);
        string edited = GUI.TextField(new Rect(28, 151, 644, 33), studentName, 80);
        if (edited != studentName)
        {
            studentName = edited;
            PlayerPrefs.SetString(StudentKey, edited);
        }
        PixelUi.Label(new Rect(28, 205, 642, 30), "Unity 6.6 • C# • OpenAI ImageGen • geração procedural", 18, PixelUi.Ink, true);
        PixelUi.Label(new Rect(28, 250, 642, 26), "Arte de Fox e Luna, cenários e folhas da floresta e da caverna", 16, PixelUi.Ink);
        PixelUi.Label(new Rect(28, 277, 642, 26), "Imagens fornecidas ao projeto. Autoria e licença não informadas.", 16, PixelUi.Muted);
        PixelUi.Label(new Rect(28, 318, 642, 26), "Fortaleza, portais, moedas, trilhas e efeitos sonoros", 16, PixelUi.Ink);
        PixelUi.Label(new Rect(28, 345, 642, 26), "Assets originais produzidos para o projeto.", 16, PixelUi.Muted);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
public sealed class CharacterSelection : MonoBehaviour
{
    [FormerlySerializedAs("marioPrefab")]
    [SerializeField] private PlayerController foxPrefab;
    [FormerlySerializedAs("luigiPrefab")]
    [SerializeField] private PlayerController lunaPrefab;

    private static readonly Vector2 MenuSize = new Vector2(640, 472);
    private static readonly Rect FoxCard = new Rect(32, 100, 278, 192);
    private static readonly Rect LunaCard = new Rect(330, 100, 278, 192);
    private static readonly Rect StartButton = new Rect(32, 315, 576, 50);
    private static readonly Rect MenuButton = new Rect(32, 407, 576, 43);
    private static readonly Color FoxColor = new Color32(255, 168, 94, 255);
    private static readonly Color LunaColor = new Color32(161, 216, 252, 255);

    private Sprite foxPortrait;
    private Sprite lunaPortrait;
    private bool lunaSelected;
    private bool started;
    private bool isConfigured;

    private void Awake()
    {
        isConfigured = foxPrefab != null && lunaPrefab != null;
        foxPortrait = foxPrefab != null ? foxPrefab.GetComponentInChildren<SpriteRenderer>(true)?.sprite : null;
        lunaPortrait = lunaPrefab != null ? lunaPrefab.GetComponentInChildren<SpriteRenderer>(true)?.sprite : null;
        if (!isConfigured)
        {
            Debug.LogError("Vincule os dois prefabs no componente CharacterSelection.", this);
        }
    }

    private void Update()
    {
        if (started)
        {
            return;
        }

        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                started = ForestLevel.OpenMenu();
                return;
            }

            if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
            {
                lunaSelected = false;
            }

            if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
            {
                lunaSelected = true;
            }

            if (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame)
            {
                StartPhase();
                return;
            }
        }

        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
        {
            return;
        }

        Vector2 pointer = PixelUi.Pointer(MenuSize);
        if (FoxCard.Contains(pointer))
        {
            lunaSelected = false;
        }
        else if (LunaCard.Contains(pointer))
        {
            lunaSelected = true;
        }
        else if (StartButton.Contains(pointer))
        {
            StartPhase();
        }
        else if (MenuButton.Contains(pointer))
        {
            started = ForestLevel.OpenMenu();
        }
    }

    private void StartPhase()
    {
        if (started || !isConfigured)
        {
            return;
        }

        PlayerController prefab = lunaSelected ? lunaPrefab : foxPrefab;
        started = ForestLevel.LoadFor(prefab);
    }

    private void OnGUI()
    {
        if (started || Event.current.type != EventType.Repaint) return;
        PixelUi.Fill(new Rect(0, 0, Screen.width, Screen.height), PixelUi.Night);
        Matrix4x4 old = PixelUi.Begin(MenuSize);
        PixelUi.Frame(new Rect(Vector2.zero, MenuSize), PixelUi.Gold);
        PixelUi.Label(new Rect(32, 25, 576, 55), "Escolha seu personagem", 34, PixelUi.Ink, true);
        Vector2 pointer = PixelUi.Pointer(MenuSize);
        DrawCard(FoxCard, "Fox", foxPortrait, FoxColor, !lunaSelected, pointer);
        DrawCard(LunaCard, "Luna", lunaPortrait, LunaColor, lunaSelected, pointer);
        PixelUi.Button(StartButton, isConfigured ? "Iniciar fase" : "Sele\u00e7\u00e3o indispon\u00edvel", pointer, isConfigured);
        PixelUi.Label(new Rect(32, 372, 576, 29), "\u2190 / \u2192 ou A / D para escolher  \u2022  Enter para iniciar",
            16, PixelUi.Muted, align: TextAnchor.MiddleCenter);
        PixelUi.Button(MenuButton, "Menu principal", pointer);
        GUI.matrix = old;
    }

    private static void DrawCard(Rect rect, string name, Sprite portrait, Color accent, bool selected, Vector2 pointer)
    {
        Color outline = selected ? accent : PixelUi.Hover;
        PixelUi.Fill(rect, outline);
        PixelUi.Fill(new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4),
            rect.Contains(pointer) ? PixelUi.Hover : PixelUi.Tile);
        PixelUi.Fill(new Rect(rect.center.x - 45, rect.y + 15, 90, 94), PixelUi.Panel);
        PixelUi.Sprite(new Rect(rect.x + 21, rect.y + 5, rect.width - 42, 107), portrait);
        PixelUi.Label(new Rect(rect.x, rect.y + 111, rect.width, 40), name,
            26, accent, true, TextAnchor.MiddleCenter);
        if (selected)
            PixelUi.Label(new Rect(rect.x, rect.y + 151, rect.width, 25), "Selecionado",
                15, PixelUi.Ink, align: TextAnchor.MiddleCenter);
    }
}

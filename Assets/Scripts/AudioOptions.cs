using UnityEngine;
using UnityEngine.InputSystem;

internal sealed class AudioOptions
{
    internal static readonly Vector2 Size = new Vector2(520, 338);
    internal static readonly Rect Back = new Rect(28, 259, 464, 48);
    private static readonly Rect Music = new Rect(35, 128, 450, 24);
    private static readonly Rect Effects = new Rect(35, 203, 450, 24);
    private int dragged;

    internal void Update(Vector2 pointer)
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.isPressed)
        {
            Finish();
            return;
        }

        if (mouse.leftButton.wasPressedThisFrame)
        {
            dragged = Music.Contains(pointer) ? 1 : Effects.Contains(pointer) ? 2 : 0;
        }

        if (dragged == 0) return;
        Rect track = dragged == 1 ? Music : Effects;
        float value = Mathf.Round(Mathf.Clamp01((pointer.x - track.x) / track.width) * 100) / 100;
        if (dragged == 1) AudioManager.SavedMusicVolume = value;
        else AudioManager.SavedEffectsVolume = value;
    }

    internal void Finish()
    {
        if (dragged == 0) return;
        dragged = 0;
        PlayerPrefs.Save();
    }

    internal void Draw()
    {
        Matrix4x4 old = PixelUi.Begin(Size);
        Vector2 pointer = PixelUi.Pointer(Size);
        PixelUi.Frame(new Rect(Vector2.zero, Size), PixelUi.Mint);
        PixelUi.Label(new Rect(30, 20, 460, 55), "Configurações", 32, PixelUi.Ink, true);
        DrawTrack(Music, "Música", AudioManager.SavedMusicVolume);
        DrawTrack(Effects, "Efeitos sonoros", AudioManager.SavedEffectsVolume);
        PixelUi.Button(Back, "Voltar", pointer);
        GUI.matrix = old;
    }

    private static void DrawTrack(Rect track, string title, float value)
    {
        Rect caption = new Rect(track.x, track.y - 35, track.width, 27);
        PixelUi.Label(caption, title, 19, PixelUi.Ink, true);
        PixelUi.Label(caption, $"{Mathf.RoundToInt(value * 100)}%", 18, PixelUi.Mint, true, TextAnchor.MiddleRight);
        PixelUi.Fill(track, PixelUi.Night);
        PixelUi.Fill(new Rect(track.x + 2, track.y + 4, (track.width - 4) * value, track.height - 8), PixelUi.Mint);
        float handle = Mathf.Lerp(track.x + 3, track.xMax - 10, value);
        PixelUi.Fill(new Rect(handle, track.y + 1, 7, track.height - 2), PixelUi.Ink);
    }
}

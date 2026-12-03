using UnityEngine;
using UnityEngine.InputSystem;

internal static class PixelUi
{
    internal static readonly Color Night = new Color32(11, 17, 29, 255);
    internal static readonly Color Panel = new Color32(24, 34, 51, 255);
    internal static readonly Color Tile = new Color32(34, 48, 65, 255);
    internal static readonly Color Hover = new Color32(53, 73, 88, 255);
    internal static readonly Color Muted = new Color32(185, 204, 216, 255);
    internal static readonly Color Ink = new Color32(250, 246, 225, 255);
    internal static readonly Color Gold = new Color32(255, 210, 120, 255);
    internal static readonly Color Mint = new Color32(135, 226, 190, 255);
    private static GUIStyle label;

    internal static float Scale(Vector2 size) =>
        Mathf.Max(0.01f, Mathf.Min(1.25f, Screen.width / (size.x + 24), Screen.height / (size.y + 24)));

    internal static Vector2 Origin(Vector2 size, float scale) =>
        (new Vector2(Screen.width, Screen.height) - size * scale) * 0.5f;

    internal static Vector2 Pointer(Vector2 size)
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return new Vector2(-10000, -10000);
        Vector2 point = mouse.position.ReadValue();
        point.y = Screen.height - point.y;
        float scale = Scale(size);
        return (point - Origin(size, scale)) / scale;
    }

    internal static Matrix4x4 Begin(Vector2 size)
    {
        float scale = Scale(size);
        Matrix4x4 previous = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Origin(size, scale), Quaternion.identity, new Vector3(scale, scale, 1));
        return previous;
    }

    internal static void Fill(Rect rect, Color color) =>
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, color, 0f, 0f);

    internal static void Shade() =>
        Fill(new Rect(0, 0, Screen.width, Screen.height), new Color32(7, 12, 22, 195));

    internal static void Frame(Rect rect, Color accent)
    {
        Fill(new Rect(rect.x + 5, rect.y + 6, rect.width, rect.height), Night);
        Fill(rect, new Color32(61, 83, 100, 255));
        Fill(new Rect(rect.x + 2, rect.y + 2, rect.width - 4, rect.height - 4), Panel);
        Fill(new Rect(rect.x + 2, rect.y + 2, rect.width - 4, 3), accent);
        Fill(new Rect(rect.x + 2, rect.y + 5, 7, 5), accent);
        Fill(new Rect(rect.xMax - 9, rect.y + 5, 7, 5), accent);
    }

    internal static void Label(Rect rect, string content, int size, Color color,
        bool bold = false, TextAnchor align = TextAnchor.MiddleLeft)
    {
        label ??= new GUIStyle(GUI.skin.label) { padding = new RectOffset(), clipping = TextClipping.Clip };
        label.fontSize = size;
        label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
        label.alignment = align;
        label.normal.textColor = color;
        GUI.Label(rect, content, label);
    }

    internal static void Button(Rect rect, string content, Vector2 pointer, bool primary = false)
    {
        bool hover = rect.Contains(pointer);
        Fill(new Rect(rect.x, rect.y + 3, rect.width, rect.height), Night);
        Fill(rect, primary ? (hover ? Ink : Gold) : (hover ? Hover : Tile));
        Fill(new Rect(rect.x, rect.y, 4, rect.height), primary ? new Color32(210, 153, 71, 255) : Mint);
        Label(rect, content, 20, primary ? Night : Ink, true, TextAnchor.MiddleCenter);
    }

    internal static void Sprite(Rect target, Sprite sprite)
    {
        if (sprite == null) return;
        Texture2D texture = sprite.texture;
        Rect rect = sprite.rect;
        float scale = Mathf.Min(target.width / rect.width, target.height / rect.height);
        Vector2 size = rect.size * scale;
        Rect fitted = new Rect(target.center - size * .5f, size);
        GUI.DrawTextureWithTexCoords(fitted, texture, new Rect(rect.x / texture.width,
            rect.y / texture.height, rect.width / texture.width, rect.height / texture.height));
    }
}

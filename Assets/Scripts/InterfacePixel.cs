using UnityEngine;
using UnityEngine.InputSystem;

internal static class InterfacePixel
{
    internal static readonly Color Noite = new Color32(11, 17, 29, 255);
    internal static readonly Color Painel = new Color32(24, 34, 51, 255);
    internal static readonly Color Bloco = new Color32(34, 48, 65, 255);
    internal static readonly Color Realce = new Color32(53, 73, 88, 255);
    internal static readonly Color Suave = new Color32(185, 204, 216, 255);
    internal static readonly Color Tinta = new Color32(250, 246, 225, 255);
    internal static readonly Color Dourado = new Color32(255, 210, 120, 255);
    internal static readonly Color Menta = new Color32(135, 226, 190, 255);
    private static GUIStyle estiloRotulo;

    internal static float Escala(Vector2 tamanho) =>
        Mathf.Max(0.01f, Mathf.Min(1.25f, Screen.width / (tamanho.x + 24), Screen.height / (tamanho.y + 24)));

    internal static Vector2 Origem(Vector2 tamanho, float escala) =>
        (new Vector2(Screen.width, Screen.height) - tamanho * escala) * 0.5f;

    internal static Vector2 Ponteiro(Vector2 tamanho)
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return new Vector2(-10000, -10000);
        Vector2 ponto = mouse.position.ReadValue();
        ponto.y = Screen.height - ponto.y;
        float escala = Escala(tamanho);
        return (ponto - Origem(tamanho, escala)) / escala;
    }

    internal static Matrix4x4 Iniciar(Vector2 tamanho)
    {
        float escala = Escala(tamanho);
        Matrix4x4 anterior = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Origem(tamanho, escala), Quaternion.identity, new Vector3(escala, escala, 1));
        return anterior;
    }

    internal static void Preencher(Rect retangulo, Color cor) =>
        GUI.DrawTexture(retangulo, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, cor, 0f, 0f);

    internal static void Escurecer() =>
        Preencher(new Rect(0, 0, Screen.width, Screen.height), new Color32(7, 12, 22, 195));

    internal static void Moldura(Rect retangulo, Color destaque)
    {
        Preencher(new Rect(retangulo.x + 5, retangulo.y + 6, retangulo.width, retangulo.height), Noite);
        Preencher(retangulo, new Color32(61, 83, 100, 255));
        Preencher(new Rect(retangulo.x + 2, retangulo.y + 2, retangulo.width - 4, retangulo.height - 4), Painel);
        Preencher(new Rect(retangulo.x + 2, retangulo.y + 2, retangulo.width - 4, 3), destaque);
        Preencher(new Rect(retangulo.x + 2, retangulo.y + 5, 7, 5), destaque);
        Preencher(new Rect(retangulo.xMax - 9, retangulo.y + 5, 7, 5), destaque);
    }

    internal static void Rotulo(Rect retangulo, string conteudo, int tamanho, Color cor,
        bool negrito = false, TextAnchor alinhamento = TextAnchor.MiddleLeft)
    {
        estiloRotulo ??= new GUIStyle(GUI.skin.label) { padding = new RectOffset(), clipping = TextClipping.Clip };
        estiloRotulo.fontSize = tamanho;
        estiloRotulo.fontStyle = negrito ? FontStyle.Bold : FontStyle.Normal;
        estiloRotulo.alignment = alinhamento;
        estiloRotulo.normal.textColor = cor;
        GUI.Label(retangulo, conteudo, estiloRotulo);
    }

    internal static void Botao(Rect retangulo, string conteudo, Vector2 ponteiro, bool principal = false)
    {
        bool sobreposto = retangulo.Contains(ponteiro);
        Preencher(new Rect(retangulo.x, retangulo.y + 3, retangulo.width, retangulo.height), Noite);
        Preencher(retangulo, principal ? (sobreposto ? Tinta : Dourado) : (sobreposto ? Realce : Bloco));
        Preencher(new Rect(retangulo.x, retangulo.y, 4, retangulo.height), principal ? new Color32(210, 153, 71, 255) : Menta);
        Rotulo(retangulo, conteudo, 20, principal ? Noite : Tinta, true, TextAnchor.MiddleCenter);
    }

    internal static void DesenharSprite(Rect destino, Sprite sprite)
    {
        if (sprite == null) return;
        Texture2D textura = sprite.texture;
        Rect retangulo = sprite.rect;
        float escala = Mathf.Min(destino.width / retangulo.width, destino.height / retangulo.height);
        Vector2 tamanho = retangulo.size * escala;
        Rect ajustado = new Rect(destino.center - tamanho * .5f, tamanho);
        GUI.DrawTextureWithTexCoords(ajustado, textura, new Rect(retangulo.x / textura.width,
            retangulo.y / textura.height, retangulo.width / textura.width, retangulo.height / textura.height));
    }
}

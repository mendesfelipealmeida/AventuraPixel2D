using UnityEngine;
using UnityEngine.InputSystem;

internal sealed class ConfiguracaoAudio
{
    internal static readonly Vector2 Tamanho = new Vector2(520, 338);
    internal static readonly Rect Voltar = new Rect(28, 259, 464, 48);
    private static readonly Rect Musica = new Rect(35, 128, 450, 24);
    private static readonly Rect Efeitos = new Rect(35, 203, 450, 24);
    private int controleEmArraste;

    internal void Atualizar(Vector2 ponteiro)
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.isPressed)
        {
            ConcluirAjuste();
            return;
        }

        if (mouse.leftButton.wasPressedThisFrame)
        {
            controleEmArraste = Musica.Contains(ponteiro) ? 1 : Efeitos.Contains(ponteiro) ? 2 : 0;
        }

        if (controleEmArraste == 0) return;
        Rect trilho = controleEmArraste == 1 ? Musica : Efeitos;
        float valor = Mathf.Round(Mathf.Clamp01((ponteiro.x - trilho.x) / trilho.width) * 100) / 100;
        if (controleEmArraste == 1) GerenciadorAudio.VolumeMusicaSalvo = valor;
        else GerenciadorAudio.VolumeEfeitosSalvo = valor;
    }

    internal void ConcluirAjuste()
    {
        if (controleEmArraste == 0) return;
        controleEmArraste = 0;
        PlayerPrefs.Save();
    }

    internal void Desenhar()
    {
        Matrix4x4 anterior = InterfacePixel.Iniciar(Tamanho);
        Vector2 ponteiro = InterfacePixel.Ponteiro(Tamanho);
        InterfacePixel.Moldura(new Rect(Vector2.zero, Tamanho), InterfacePixel.Menta);
        InterfacePixel.Rotulo(new Rect(30, 20, 460, 55), "Configurações", 32, InterfacePixel.Tinta, true);
        DesenharControle(Musica, "Música", GerenciadorAudio.VolumeMusicaSalvo);
        DesenharControle(Efeitos, "Efeitos sonoros", GerenciadorAudio.VolumeEfeitosSalvo);
        InterfacePixel.Botao(Voltar, "Voltar", ponteiro);
        GUI.matrix = anterior;
    }

    private static void DesenharControle(Rect trilho, string titulo, float valor)
    {
        Rect legenda = new Rect(trilho.x, trilho.y - 35, trilho.width, 27);
        InterfacePixel.Rotulo(legenda, titulo, 19, InterfacePixel.Tinta, true);
        InterfacePixel.Rotulo(legenda, $"{Mathf.RoundToInt(valor * 100)}%", 18, InterfacePixel.Menta, true, TextAnchor.MiddleRight);
        InterfacePixel.Preencher(trilho, InterfacePixel.Noite);
        InterfacePixel.Preencher(new Rect(trilho.x + 2, trilho.y + 4, (trilho.width - 4) * valor, trilho.height - 8), InterfacePixel.Menta);
        float posicaoMarcador = Mathf.Lerp(trilho.x + 3, trilho.xMax - 10, valor);
        InterfacePixel.Preencher(new Rect(posicaoMarcador, trilho.y + 1, 7, trilho.height - 2), InterfacePixel.Tinta);
    }
}

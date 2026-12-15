using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(BoxCollider2D))]
public sealed class EscadaFase : MonoBehaviour
{
    private const float MargemEntradaNoTopo = 0.48f;
    private const float MargemEntradaNaBase = 0.09f;
    private const float DistanciaSaida = 1.05f;
    [SerializeField] private float deslocamentoEixo;

    private BoxCollider2D zona;

    internal float EixoX => transform.position.x + deslocamentoEixo;
    internal float Base => zona.bounds.min.y + MargemEntradaNaBase;
    internal float Topo => zona.bounds.max.y - MargemEntradaNoTopo;
    internal float SaidaX => EixoX + DistanciaSaida;

    private void Awake() => zona = GetComponent<BoxCollider2D>();

    internal bool AceitaEntrada(Bounds personagem, float direcao)
    {
        if (!isActiveAndEnabled || !zona.enabled || !zona.bounds.Intersects(personagem)) return false;

        float pes = personagem.min.y;
        return direcao > 0f ? pes < Topo - 0.06f : pes > Base + 0.06f;
    }

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }
}

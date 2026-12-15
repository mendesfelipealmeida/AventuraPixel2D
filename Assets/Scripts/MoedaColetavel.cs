using UnityEngine.Serialization;
using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class MoedaColetavel : MonoBehaviour
{
    private static readonly int EstadoGiro = Animator.StringToHash("Base Layer.Girar");
    private static readonly Vector2[] TrajetoriasFaiscas =
    {
        new Vector2(0f, 0.48f), new Vector2(-0.36f, 0.26f), new Vector2(0.38f, 0.23f),
        new Vector2(-0.22f, -0.14f), new Vector2(0.23f, -0.12f)
    };

    [FormerlySerializedAs("rotationAnimator")]
    [SerializeField] private Animator animadorRotacao;
    [FormerlySerializedAs("sparkleSprite")]
    [SerializeField] private Sprite spriteFaisca;

    private void Start()
    {
        if (animadorRotacao != null)
        {
            float deslocamento = Mathf.Repeat(transform.position.x * 0.17f, 1f);
            animadorRotacao.Play(EstadoGiro, 0, deslocamento);
        }
    }

    internal IEnumerator ExibirColeta()
    {
        if (spriteFaisca == null)
        {
            yield break;
        }

        // A moeda já está inativa. O efeito fica no grupo ativo da cena.
        var efeito = new GameObject("Brilho da moeda");
        efeito.transform.SetParent(transform.parent, true);
        efeito.transform.position = transform.position;
        var faiscas = new SpriteRenderer[TrajetoriasFaiscas.Length];
        SpriteRenderer renderizadorMoeda = animadorRotacao != null ? animadorRotacao.GetComponent<SpriteRenderer>() : null;
        for (int indice = 0; indice < faiscas.Length; indice++)
        {
            var faisca = new GameObject("Faísca");
            faisca.transform.SetParent(efeito.transform, false);
            SpriteRenderer renderizador = faisca.AddComponent<SpriteRenderer>();
            renderizador.sprite = spriteFaisca;
            renderizador.sortingOrder = 14;
            if (renderizadorMoeda != null && renderizadorMoeda.sharedMaterial != null)
            {
                renderizador.sharedMaterial = renderizadorMoeda.sharedMaterial;
            }

            faiscas[indice] = renderizador;
        }

        const float duracao = 0.36f;
        for (float tempoDecorrido = 0f; tempoDecorrido < duracao; tempoDecorrido += Time.deltaTime)
        {
            float progresso = tempoDecorrido / duracao;
            float dispersao = 1f - (1f - progresso) * (1f - progresso);
            float opacidade = 1f - progresso * progresso;
            for (int indice = 0; indice < faiscas.Length; indice++)
            {
                SpriteRenderer faisca = faiscas[indice];
                faisca.transform.localPosition = TrajetoriasFaiscas[indice] * (0.32f + 0.68f * dispersao);
                faisca.transform.localScale = Vector3.one * Mathf.Lerp(indice == 0 ? 1.2f : 0.82f, 0.22f, progresso);
                faisca.color = new Color(1f, 1f, 1f, opacidade);
            }

            yield return null;
        }

        Destroy(efeito);
    }
}

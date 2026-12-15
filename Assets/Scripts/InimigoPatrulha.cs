using UnityEngine.Serialization;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public sealed class InimigoPatrulha : MonoBehaviour
{
    private static readonly int EmMovimento = Animator.StringToHash("IsMoving");
    private static readonly int GatilhoDerrota = Animator.StringToHash("Defeat");

    [FormerlySerializedAs("patrolHalfWidth")]
    [SerializeField, Min(0.1f)] private float meiaLarguraPatrulha = 1f;
    [FormerlySerializedAs("patrolSpeed")]
    [SerializeField, Min(0f)] private float velocidadePatrulha = 1.5f;
    [FormerlySerializedAs("visualAnimator")]
    [SerializeField] private Animator animadorVisual;
    [FormerlySerializedAs("spriteFacesLeft")]
    [SerializeField] private bool spriteVoltadoParaEsquerda;

    private ControladorFase fase;
    private Rigidbody2D corpo;
    private BoxCollider2D colisorDano;
    private SpriteRenderer renderizadorVisual;
    private Vector2 origem;
    private float distanciaPercorrida;
    private bool derrotado;

    internal float Topo => colisorDano.bounds.max.y;
    internal bool PodeCausarDano => isActiveAndEnabled && !derrotado;

    private void Awake()
    {
        fase = GetComponentInParent<ControladorFase>();
        corpo = GetComponent<Rigidbody2D>();
        colisorDano = GetComponent<BoxCollider2D>();
        origem = corpo.position;
        if (animadorVisual != null)
        {
            renderizadorVisual = animadorVisual.GetComponent<SpriteRenderer>();
        }
    }

    private void FixedUpdate()
    {
        bool emMovimento = !derrotado && fase != null && fase.EmJogo && velocidadePatrulha > 0f;
        if (animadorVisual != null)
        {
            animadorVisual.SetBool(EmMovimento, emMovimento);
        }

        if (!emMovimento)
        {
            return;
        }

        distanciaPercorrida = Mathf.Repeat(distanciaPercorrida + velocidadePatrulha * Time.fixedDeltaTime, 4f * meiaLarguraPatrulha);
        float deslocamento = Mathf.PingPong(distanciaPercorrida + meiaLarguraPatrulha, 2f * meiaLarguraPatrulha) - meiaLarguraPatrulha;
        float alvoX = origem.x + deslocamento;
        if (renderizadorVisual != null && !Mathf.Approximately(alvoX, corpo.position.x))
        {
            bool indoParaEsquerda = alvoX < corpo.position.x;
            renderizadorVisual.flipX = indoParaEsquerda != spriteVoltadoParaEsquerda;
        }

        corpo.MovePosition(new Vector2(alvoX, origem.y));
    }

    internal void Derrotar()
    {
        derrotado = true;
        colisorDano.enabled = false;
        corpo.linearVelocity = Vector2.zero;
        if (animadorVisual == null || animadorVisual.runtimeAnimatorController == null)
        {
            gameObject.SetActive(false);
            return;
        }

        animadorVisual.SetTrigger(GatilhoDerrota);
    }

    private void Update()
    {
        if (!derrotado || animadorVisual == null)
        {
            return;
        }

        AnimatorStateInfo estado = animadorVisual.GetCurrentAnimatorStateInfo(0);
        if (estado.normalizedTime >= 1f && (estado.IsName("Base Layer.Death") || estado.IsName("Base Layer.Derrota")))
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (fase != null)
        {
            fase.TratarContatoInimigo(this, outro);
        }
    }
}

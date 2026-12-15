using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public sealed class ControladorPersonagem : MonoBehaviour
{
    private const float ToleranciaVerticalSolo = 0.05f;
    private const float FolgaEscada = 0.06f;
    private const float VelocidadeAlinhamento = 10f;

    [FormerlySerializedAs("moveSpeed")]
    [SerializeField, Min(0f)] private float velocidadeMovimento = 6f;
    [SerializeField, Min(0f)] private float velocidadeCorrida = 8.5f;
    [SerializeField, Min(0f)] private float velocidadeEscalada = 3.2f;
    [FormerlySerializedAs("jumpSpeed")]
    [SerializeField, Min(0f)] private float velocidadePulo = 10f;
    [FormerlySerializedAs("groundLayers")]
    [SerializeField] private LayerMask camadasSolo = Physics2D.DefaultRaycastLayers;
    [FormerlySerializedAs("groundCheckDistance")]
    [SerializeField, Min(0.01f)] private float distanciaVerificacaoSolo = 0.08f;

    private readonly RaycastHit2D[] contatosSolo = new RaycastHit2D[8];
    private EscadaFase[] escadas;
    private Rigidbody2D corpo;
    private BoxCollider2D colisorCorpo;
    private InputAction movimento;
    private InputAction pulo;
    private InputAction corrida;
    private InputAction escalada;
    private EscadaFase escada;
    private float gravidadeNormal;
    private float direcaoBloqueadaNaEscada;
    private bool concluindoSubida;
    private bool puloSolicitado;
    private bool puloAereoDisponivel = true;

    internal bool NoSolo { get; private set; }
    internal bool Correndo { get; private set; }
    internal bool NaEscada => escada != null;

    private void Awake()
    {
        corpo = GetComponent<Rigidbody2D>();
        colisorCorpo = GetComponent<BoxCollider2D>();
        gravidadeNormal = corpo.gravityScale;
        escadas = FindObjectsByType<EscadaFase>();

        movimento = new InputAction("Movimento", InputActionType.Value, expectedControlType: "Axis");
        movimento.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/d")
            .With("Positive", "<Keyboard>/rightArrow");
        pulo = new InputAction("Pulo", InputActionType.Button, "<Keyboard>/space");
        pulo.performed += SolicitarPulo;
        corrida = new InputAction("Corrida", InputActionType.Button);
        corrida.AddBinding("<Keyboard>/leftShift");
        corrida.AddBinding("<Keyboard>/rightShift");
        escalada = new InputAction("Escalada", InputActionType.Value, expectedControlType: "Axis");
        escalada.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/s")
            .With("Negative", "<Keyboard>/downArrow")
            .With("Positive", "<Keyboard>/w")
            .With("Positive", "<Keyboard>/upArrow");
    }

    private void OnEnable()
    {
        movimento.Enable();
        pulo.Enable();
        corrida.Enable();
        escalada.Enable();
    }

    private void OnDisable()
    {
        movimento.Disable();
        pulo.Disable();
        corrida.Disable();
        escalada.Disable();
        puloSolicitado = false;
    }

    private void OnDestroy()
    {
        pulo.performed -= SolicitarPulo;
        movimento.Dispose();
        pulo.Dispose();
        corrida.Dispose();
        escalada.Dispose();
        SairDaEscada();
    }

    private void SolicitarPulo(InputAction.CallbackContext contexto)
    {
        puloSolicitado = true;
    }

    private void FixedUpdate()
    {
        Vector2 velocidade = corpo.linearVelocity;
        float horizontal = movimento.ReadValue<float>();
        float vertical = escalada.ReadValue<float>();
        if (vertical == 0f) direcaoBloqueadaNaEscada = 0f;

        // Um contato em repouso pode deixar uma pequena velocidade positiva após um passo da física.
        NoSolo = !NaEscada && velocidade.y <= ToleranciaVerticalSolo && EstaNoSolo();
        if (NoSolo) puloAereoDisponivel = true;

        if (NaEscada && (puloSolicitado || (!concluindoSubida &&
            ((horizontal != 0f && vertical == 0f) ||
            (vertical < 0f && colisorCorpo.bounds.min.y <= escada.Base + FolgaEscada)))))
        {
            SairDaEscada();
            direcaoBloqueadaNaEscada = vertical;
            velocidade = corpo.linearVelocity;
        }

        if (!NaEscada && vertical != 0f && vertical != direcaoBloqueadaNaEscada && !puloSolicitado)
        {
            escada = ProcurarEscada(vertical);
            if (NaEscada) corpo.gravityScale = 0f;
        }

        if (NaEscada)
        {
            MoverNaEscada(vertical, horizontal);
            return;
        }

        Correndo = horizontal != 0f && corrida.IsPressed();
        velocidade.x = horizontal * (Correndo ? velocidadeCorrida : velocidadeMovimento);
        if (puloSolicitado && (NoSolo || puloAereoDisponivel))
        {
            if (!NoSolo)
            {
                puloAereoDisponivel = false;
            }

            NoSolo = false;
            velocidade.y = velocidadePulo;
            GerenciadorAudio.Atual?.ReproduzirPulo();
        }

        puloSolicitado = false;
        corpo.linearVelocity = velocidade;
    }

    internal void ReporAposPerdaDeVida()
    {
        SairDaEscada();
        direcaoBloqueadaNaEscada = 0f;
        Correndo = false;
        NoSolo = false;
        puloSolicitado = false;
        puloAereoDisponivel = true;
    }

    internal void SairDaEscada()
    {
        if (!NaEscada) return;
        escada = null;
        concluindoSubida = false;
        if (corpo == null) return;
        corpo.gravityScale = gravidadeNormal;
        corpo.linearVelocity = Vector2.zero;
    }

    private EscadaFase ProcurarEscada(float direcao)
    {
        Bounds limites = colisorCorpo.bounds;
        EscadaFase maisProxima = null;
        float menorDistancia = float.PositiveInfinity;
        foreach (EscadaFase candidata in escadas)
        {
            if (candidata == null || candidata.gameObject.scene != gameObject.scene ||
                !candidata.AceitaEntrada(limites, direcao)) continue;

            float distancia = Mathf.Abs(candidata.EixoX - corpo.position.x);
            if (distancia >= menorDistancia) continue;
            maisProxima = candidata;
            menorDistancia = distancia;
        }
        return maisProxima;
    }

    private void MoverNaEscada(float vertical, float horizontal)
    {
        Correndo = false;
        NoSolo = false;
        float passo = Time.fixedDeltaTime;
        float pes = colisorCorpo.bounds.min.y;
        float alturaSaida = escada.Topo + FolgaEscada;

        if (!concluindoSubida && pes >= alturaSaida - 0.015f && (vertical > 0f || horizontal > 0f))
            concluindoSubida = true;

        if (concluindoSubida)
        {
            float distanciaSaida = escada.SaidaX - corpo.position.x;
            if (distanciaSaida <= 0.02f)
            {
                SairDaEscada();
                direcaoBloqueadaNaEscada = 1f;
                corpo.linearVelocity = new Vector2(horizontal * velocidadeMovimento, 0f);
                return;
            }

            corpo.linearVelocity = new Vector2(Mathf.Min(velocidadeMovimento, distanciaSaida / passo), 0f);
            return;
        }

        float distanciaEixo = escada.EixoX - corpo.position.x;
        float velocidadeX = Mathf.Clamp(distanciaEixo / passo, -VelocidadeAlinhamento, VelocidadeAlinhamento);
        float alvo = vertical == 0f
            ? pes
            : Mathf.Clamp(pes + vertical * velocidadeEscalada * passo, escada.Base, alturaSaida);
        float velocidadeY = Mathf.Abs(distanciaEixo) <= FolgaEscada
            ? Mathf.Clamp((alvo - pes) / passo, -velocidadeEscalada, velocidadeEscalada)
            : 0f;
        corpo.linearVelocity = new Vector2(velocidadeX, velocidadeY);
    }

    private bool EstaNoSolo()
    {
        var filtro = new ContactFilter2D();
        filtro.SetLayerMask(camadasSolo);
        filtro.useTriggers = false;
        int quantidadeContatos = colisorCorpo.Cast(Vector2.down, filtro, contatosSolo, distanciaVerificacaoSolo);

        for (int indice = 0; indice < quantidadeContatos; indice++)
        {
            if (contatosSolo[indice].normal.y >= 0.65f)
            {
                return true;
            }
        }

        return false;
    }
}

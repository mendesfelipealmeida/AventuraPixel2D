using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer), typeof(Animator))]
public sealed class VisualPersonagem : MonoBehaviour
{
    private static readonly int EmMovimento = Animator.StringToHash("IsMoving");
    private static readonly int NoSolo = Animator.StringToHash("IsGrounded");
    private static readonly int EmCorrida = Animator.StringToHash("Correndo");
    private static readonly int EmEscalada = Animator.StringToHash("Escalando");
    private static readonly int RitmoEscalada = Animator.StringToHash("RitmoEscalada");

    private ControladorPersonagem jogador;
    private Rigidbody2D corpo;
    private SpriteRenderer renderizadorSprite;
    private Animator animador;

    private void Awake()
    {
        corpo = GetComponentInParent<Rigidbody2D>();
        jogador = corpo.GetComponent<ControladorPersonagem>();
        renderizadorSprite = GetComponent<SpriteRenderer>();
        animador = GetComponent<Animator>();
    }

    private void Update()
    {
        Vector2 velocidade = corpo.linearVelocity;
        bool emMovimento = Mathf.Abs(velocidade.x) > 0.05f;
        if (emMovimento && !jogador.NaEscada)
        {
            renderizadorSprite.flipX = velocidade.x < 0f;
        }

        if (animador.runtimeAnimatorController == null || !animador.isActiveAndEnabled)
        {
            return;
        }

        animador.SetBool(EmMovimento, emMovimento);
        animador.SetBool(NoSolo, jogador.NoSolo);
        animador.SetBool(EmCorrida, jogador.Correndo);
        animador.SetBool(EmEscalada, jogador.NaEscada);
        animador.SetFloat(RitmoEscalada, Mathf.Abs(velocidade.y) > 0.05f ? 1f : 0f);
    }
}

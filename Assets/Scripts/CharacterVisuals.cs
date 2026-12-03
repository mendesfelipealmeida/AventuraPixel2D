using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer), typeof(Animator))]
public sealed class CharacterVisuals : MonoBehaviour
{
    private static readonly int IsMoving = Animator.StringToHash("IsMoving");
    private static readonly int IsGrounded = Animator.StringToHash("IsGrounded");

    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[8];
    private Rigidbody2D body;
    private BoxCollider2D bodyCollider;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private ContactFilter2D groundFilter;

    private void Awake()
    {
        body = GetComponentInParent<Rigidbody2D>();
        bodyCollider = body.GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        groundFilter.SetLayerMask(Physics2D.DefaultRaycastLayers);
        groundFilter.useTriggers = false;
    }

    private void Update()
    {
        Vector2 velocity = body.linearVelocity;
        bool moving = Mathf.Abs(velocity.x) > 0.05f;
        if (moving)
        {
            spriteRenderer.flipX = velocity.x < 0f;
        }

        if (animator.runtimeAnimatorController == null || !animator.isActiveAndEnabled)
        {
            return;
        }

        animator.SetBool(IsMoving, moving);
        animator.SetBool(IsGrounded, velocity.y <= 0.05f && IsSupported());
    }

    private bool IsSupported()
    {
        int count = bodyCollider.Cast(Vector2.down, groundFilter, groundHits, 0.08f);
        for (int i = 0; i < count; i++)
        {
            if (groundHits[i].normal.y >= 0.65f)
            {
                return true;
            }
        }

        return false;
    }
}

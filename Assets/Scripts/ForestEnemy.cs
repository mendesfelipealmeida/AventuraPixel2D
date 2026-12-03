using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public sealed class ForestEnemy : MonoBehaviour
{
    private static readonly int IsMoving = Animator.StringToHash("IsMoving");
    private static readonly int DefeatTrigger = Animator.StringToHash("Defeat");

    [SerializeField, Min(0.1f)] private float patrolHalfWidth = 1f;
    [SerializeField, Min(0f)] private float patrolSpeed = 1.5f;
    [SerializeField] private Animator visualAnimator;
    [SerializeField] private bool spriteFacesLeft;

    private ForestLevel level;
    private Rigidbody2D body;
    private BoxCollider2D hitbox;
    private SpriteRenderer visualRenderer;
    private Vector2 origin;
    private float travelled;
    private bool defeated;

    internal float Top => hitbox.bounds.max.y;
    internal bool CanHit => isActiveAndEnabled && !defeated;

    private void Awake()
    {
        level = GetComponentInParent<ForestLevel>();
        body = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<BoxCollider2D>();
        origin = body.position;
        if (visualAnimator != null)
        {
            visualRenderer = visualAnimator.GetComponent<SpriteRenderer>();
        }
    }

    private void FixedUpdate()
    {
        bool moving = !defeated && level != null && level.IsPlaying && patrolSpeed > 0f;
        if (visualAnimator != null)
        {
            visualAnimator.SetBool(IsMoving, moving);
        }

        if (!moving)
        {
            return;
        }

        travelled = Mathf.Repeat(travelled + patrolSpeed * Time.fixedDeltaTime, 4f * patrolHalfWidth);
        float offset = Mathf.PingPong(travelled + patrolHalfWidth, 2f * patrolHalfWidth) - patrolHalfWidth;
        float targetX = origin.x + offset;
        if (visualRenderer != null && !Mathf.Approximately(targetX, body.position.x))
        {
            bool movingLeft = targetX < body.position.x;
            visualRenderer.flipX = movingLeft != spriteFacesLeft;
        }

        body.MovePosition(new Vector2(targetX, origin.y));
    }

    internal void Defeat()
    {
        defeated = true;
        hitbox.enabled = false;
        body.linearVelocity = Vector2.zero;
        if (visualAnimator == null || visualAnimator.runtimeAnimatorController == null)
        {
            gameObject.SetActive(false);
            return;
        }

        visualAnimator.SetTrigger(DefeatTrigger);
    }

    private void Update()
    {
        if (!defeated || visualAnimator == null)
        {
            return;
        }

        AnimatorStateInfo state = visualAnimator.GetCurrentAnimatorStateInfo(0);
        if (state.normalizedTime >= 1f && (state.IsName("Base Layer.Death") || state.IsName("Base Layer.Derrota")))
        {
            gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (level != null)
        {
            level.HandleEnemyContact(this, other);
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public sealed class PlayerController : MonoBehaviour
{
    private const float GroundedVerticalTolerance = 0.05f;

    [SerializeField, Min(0f)] private float moveSpeed = 6f;
    [SerializeField, Min(0f)] private float jumpSpeed = 10f;
    [SerializeField] private LayerMask groundLayers = Physics2D.DefaultRaycastLayers;
    [SerializeField, Min(0.01f)] private float groundCheckDistance = 0.08f;

    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[8];
    private Rigidbody2D body;
    private BoxCollider2D bodyCollider;
    private InputAction move;
    private InputAction jump;
    private bool jumpRequested;
    private bool airJumpAvailable = true;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        bodyCollider = GetComponent<BoxCollider2D>();

        move = new InputAction("Move", InputActionType.Value, expectedControlType: "Axis");
        move.AddCompositeBinding("1DAxis")
            .With("Negative", "<Keyboard>/a")
            .With("Negative", "<Keyboard>/leftArrow")
            .With("Positive", "<Keyboard>/d")
            .With("Positive", "<Keyboard>/rightArrow");
        jump = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        jump.performed += RequestJump;
    }

    private void OnEnable()
    {
        move.Enable();
        jump.Enable();
    }

    private void OnDisable()
    {
        move.Disable();
        jump.Disable();
        jumpRequested = false;
    }

    private void OnDestroy()
    {
        jump.performed -= RequestJump;
        move.Dispose();
        jump.Dispose();
    }

    private void RequestJump(InputAction.CallbackContext context)
    {
        jumpRequested = true;
    }

    private void FixedUpdate()
    {
        Vector2 velocity = body.linearVelocity;
        velocity.x = move.ReadValue<float>() * moveSpeed;

        // A resting contact can leave a tiny positive velocity after a physics step.
        bool grounded = velocity.y <= GroundedVerticalTolerance && IsGrounded();
        if (grounded)
        {
            airJumpAvailable = true;
        }

        if (jumpRequested && (grounded || airJumpAvailable))
        {
            if (!grounded)
            {
                airJumpAvailable = false;
            }

            velocity.y = jumpSpeed;
            AudioManager.Current?.PlayJump();
        }

        jumpRequested = false;
        body.linearVelocity = velocity;
    }

    private bool IsGrounded()
    {
        var filter = new ContactFilter2D();
        filter.SetLayerMask(groundLayers);
        filter.useTriggers = false;
        int hitCount = bodyCollider.Cast(Vector2.down, filter, groundHits, groundCheckDistance);

        for (int i = 0; i < hitCount; i++)
        {
            if (groundHits[i].normal.y >= 0.65f)
            {
                return true;
            }
        }

        return false;
    }
}

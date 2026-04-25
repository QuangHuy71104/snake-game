using UnityEngine;

namespace Platformer2D
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController2D : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float maxSpeed = 7f;
        [SerializeField] private float acceleration = 60f;
        [SerializeField] private float airAcceleration = 35f;
        [SerializeField] private float groundDeceleration = 75f;
        [SerializeField] private float airDeceleration = 25f;

        [Header("Jump")]
        [SerializeField] private float jumpForce = 14f;
        [SerializeField] private float coyoteTime = 0.1f;
        [SerializeField] private float jumpBufferTime = 0.1f;
        [SerializeField] private float fallGravityMultiplier = 2.2f;
        [SerializeField] private float maxFallSpeed = 20f;

        [Header("Grounding")]
        [SerializeField] private LayerMask groundLayer;
        [SerializeField] private Transform groundCheck;
        [SerializeField] private Vector2 groundCheckSize = new Vector2(0.7f, 0.1f);
        [SerializeField] private float groundCheckOffset = 0.05f;

        private Rigidbody2D body;
        private Collider2D bodyCollider;
        private float horizontalInput;
        private float coyoteCounter;
        private float jumpBufferCounter;
        private bool jumpRequested;
        private bool controlsEnabled = true;
        private bool facingRight = true;

        public bool IsGrounded { get; private set; }
        public Vector2 Velocity => body.velocity;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            bodyCollider = GetComponent<Collider2D>();
        }

        private void Update()
        {
            if (!controlsEnabled)
            {
                horizontalInput = 0f;
                jumpRequested = false;
                return;
            }

            horizontalInput = Input.GetAxisRaw("Horizontal");

            if (Input.GetButtonDown("Jump"))
            {
                jumpBufferCounter = jumpBufferTime;
            }
            else
            {
                jumpBufferCounter -= Time.deltaTime;
            }

            CheckGrounded();

            if (IsGrounded)
            {
                coyoteCounter = coyoteTime;
            }
            else
            {
                coyoteCounter -= Time.deltaTime;
            }

            if (jumpBufferCounter > 0f && coyoteCounter > 0f)
            {
                jumpRequested = true;
                jumpBufferCounter = 0f;
                coyoteCounter = 0f;
            }

            if (horizontalInput > 0.01f && !facingRight)
            {
                Flip();
            }
            else if (horizontalInput < -0.01f && facingRight)
            {
                Flip();
            }
        }

        private void FixedUpdate()
        {
            if (!controlsEnabled)
            {
                float stopSpeed = Mathf.MoveTowards(body.velocity.x, 0f, groundDeceleration * Time.fixedDeltaTime);
                body.velocity = new Vector2(stopSpeed, body.velocity.y);
                return;
            }

            float targetX = horizontalInput * maxSpeed;
            float accelRate = Mathf.Abs(targetX) > 0.01f
                ? (IsGrounded ? acceleration : airAcceleration)
                : (IsGrounded ? groundDeceleration : airDeceleration);

            float newX = Mathf.MoveTowards(body.velocity.x, targetX, accelRate * Time.fixedDeltaTime);
            float newY = body.velocity.y;

            if (jumpRequested)
            {
                newY = jumpForce;
                jumpRequested = false;
            }

            body.gravityScale = newY < 0f ? fallGravityMultiplier : 1f;

            if (newY < -maxFallSpeed)
            {
                newY = -maxFallSpeed;
            }

            body.velocity = new Vector2(newX, newY);
        }

        public void ConfigureGrounding(Transform checkTransform, LayerMask mask)
        {
            groundCheck = checkTransform;
            groundLayer = mask;
        }

        public void SetControlEnabled(bool enabled)
        {
            controlsEnabled = enabled;

            if (!enabled)
            {
                horizontalInput = 0f;
                jumpRequested = false;
                jumpBufferCounter = 0f;
                coyoteCounter = 0f;
            }
        }

        public void Bounce(float bounceForce)
        {
            body.velocity = new Vector2(body.velocity.x, bounceForce);
        }

        private void CheckGrounded()
        {
            LayerMask mask = groundLayer == 0 ? Physics2D.AllLayers : groundLayer;

            if (groundCheck != null)
            {
                IsGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, mask);
                return;
            }

            if (bodyCollider == null)
            {
                IsGrounded = false;
                return;
            }

            Bounds bounds = bodyCollider.bounds;
            Vector2 position = new Vector2(bounds.center.x, bounds.min.y - groundCheckOffset);
            Vector2 size = new Vector2(bounds.size.x * 0.9f, groundCheckSize.y);
            IsGrounded = Physics2D.OverlapBox(position, size, 0f, mask);
        }

        private void Flip()
        {
            facingRight = !facingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1f;
            transform.localScale = scale;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;

            if (groundCheck != null)
            {
                Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
                return;
            }

            Collider2D existingCollider = GetComponent<Collider2D>();
            if (existingCollider == null)
            {
                return;
            }

            Bounds bounds = existingCollider.bounds;
            Vector2 position = new Vector2(bounds.center.x, bounds.min.y - groundCheckOffset);
            Vector2 size = new Vector2(bounds.size.x * 0.9f, groundCheckSize.y);
            Gizmos.DrawWireCube(position, size);
        }
    }
}

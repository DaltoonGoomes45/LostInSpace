using System.Collections.Generic;
using UnityEngine;

namespace LostInSpace.Player
{
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D), typeof(OrionInput))]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class OrionController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0)] private float walkSpeed = 4f;
        [SerializeField, Min(0)] private float runSpeed = 7f;
        [SerializeField, Min(0)] private float jumpSpeed = 12f;
        [SerializeField, Min(0)] private float climbSpeed = 3f;
        [SerializeField, Min(0)] private float gravityScale = 3f;
        [Header("Jump assistance")]
        [SerializeField, Min(0)] private float coyoteTime = 0.12f;
        [SerializeField, Min(0)] private float jumpBuffer = 0.15f;
        [SerializeField, Range(0.1f, 1f)] private float jumpReleaseMultiplier = 0.45f;
        [Header("Ground")]
        [SerializeField] private LayerMask groundMask;
        [SerializeField, Min(0.005f)] private float groundDistance = 0.06f;
        [SerializeField, Range(0f, 1f)] private float minimumGroundNormal = 0.65f;

        private Rigidbody2D body;
        private CapsuleCollider2D shape;
        private SpriteRenderer visual;
        private OrionInput input;
        private readonly RaycastHit2D[] groundHits = new RaycastHit2D[8];
        private readonly HashSet<Collider2D> ladders = new HashSet<Collider2D>();
        private float coyoteRemaining;
        private float bufferRemaining;
        private bool jumpAvailable;
        private bool jumpCut;
        private bool ladderLocked;
        private LostInSpace.Environment.MovingPlatform2D previousSupport;
        public bool IsGrounded { get; private set; }
        public bool IsClimbing { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            shape = GetComponent<CapsuleCollider2D>();
            visual = GetComponent<SpriteRenderer>();
            input = GetComponent<OrionInput>();
            body.gravityScale = gravityScale;
        }

        private void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = groundMask, useTriggers = false };
            int count = shape.Cast(Vector2.down, filter, groundHits, groundDistance);
            bool wasGrounded = IsGrounded;
            IsGrounded = false;
            LostInSpace.Environment.MovingPlatform2D support = null;
            Vector2 supportVelocity = Vector2.zero;
            for (int i = 0; i < count; i++)
            {
                var platform = groundHits[i].collider.GetComponentInParent<LostInSpace.Environment.MovingPlatform2D>();
                Vector2 candidateVelocity = platform != null ? platform.Velocity : Vector2.zero;
                if (groundHits[i].normal.y >= minimumGroundNormal &&
                    (body.linearVelocity.y - candidateVelocity.y <= 0.1f || (wasGrounded && platform != null && previousSupport == platform)))
                {
                    IsGrounded = true;
                    supportVelocity = candidateVelocity;
                    support = platform;
                    break;
                }
            }
            previousSupport = support;

            coyoteRemaining = IsGrounded ? coyoteTime : Mathf.Max(0, coyoteRemaining - dt);
            if (IsGrounded) jumpAvailable = true;
            bool jumpPressed = input.ConsumeJump();
            bufferRemaining = jumpPressed ? jumpBuffer : Mathf.Max(0, bufferRemaining - dt);

            ladders.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);
            if (Mathf.Abs(input.Vertical) < 0.1f) ladderLocked = false;
            if (ladders.Count == 0) { IsClimbing = false; ladderLocked = false; }
            else if (!ladderLocked && Mathf.Abs(input.Vertical) > 0.1f) IsClimbing = true;

            Vector2 velocity = body.linearVelocity;
            velocity.x = input.Horizontal * (input.Running ? runSpeed : walkSpeed);
            if (IsGrounded && !IsClimbing)
            {
                velocity.x += supportVelocity.x;
                if (support != null) velocity.y = supportVelocity.y;
            }
            if (IsClimbing) velocity.y = input.Vertical * climbSpeed;

            if ((jumpPressed || bufferRemaining > 0) && (IsClimbing || (jumpAvailable && (IsGrounded || coyoteRemaining > 0))))
            {
                ladderLocked = IsClimbing;
                IsClimbing = false;
                IsGrounded = false;
                jumpAvailable = false;
                bufferRemaining = coyoteRemaining = 0;
                velocity.y = jumpSpeed;
                LostInSpace.Core.SignalAudio.Play(LostInSpace.Core.Cue.Jump);
                jumpCut = false;
            }
            if (!IsGrounded && !IsClimbing && !input.JumpHeld && !jumpCut && velocity.y > 0)
            {
                velocity.y *= jumpReleaseMultiplier;
                jumpCut = true;
            }
            body.gravityScale = IsClimbing ? 0f : gravityScale;
            body.linearVelocity = velocity;
            if (Mathf.Abs(input.Horizontal) > 0.01f) visual.flipX = input.Horizontal < 0;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.isTrigger && other.GetComponent<OrionLadder>() != null) ladders.Add(other);
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            ladders.Remove(other);
            if (ladders.Count == 0)
            {
                IsClimbing = false;
                body.gravityScale = gravityScale;
            }
        }
        private void OnDisable()
        {
            ladders.Clear();
            previousSupport = null;
            IsClimbing = IsGrounded = jumpAvailable = ladderLocked = false;
            coyoteRemaining = bufferRemaining = 0;
            if (body != null) body.gravityScale = gravityScale;
        }

        // Shared reset point for respawn; does not change the configured movement values.
        public void ResetMovementState()
        {
            OnDisable();
            jumpCut = false;
            if (body != null)
            {
                body.gravityScale = gravityScale;
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0;
            }
            if (input != null) input.ClearTransientState();
        }
    }
}

using System;
using LostInSpace.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LostInSpace.Player
{
    [DefaultExecutionOrder(1000)]
    [RequireComponent(typeof(OrionController), typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    public sealed class OrionRespawn : MonoBehaviour
    {
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private CameraFollow2D followCamera;
        [SerializeField] private LayerMask solidLayers = ~0;
        [SerializeField] private LayerMask groundLayers;
        [SerializeField, Min(0)] private float safeSearchHeight = 3;
        [SerializeField, Min(0.05f)] private float safeSearchStep = 0.25f;
        [SerializeField, Min(0.05f)] private float supportDistance = 0.4f;
        [SerializeField, Min(0)] private float cooldown = 0.2f;
        private Rigidbody2D body;
        private CapsuleCollider2D capsule;
        private OrionController movement;
        private OrionHealth health;
        private Vector2 initialPosition;
        private Transform requestedDestination;
        private bool pending;
        private bool restoreInterpolation;
        private bool reportedBlocked;
        private RigidbodyInterpolation2D interpolation;
        private float nextAllowedTime;
        private readonly Collider2D[] overlaps = new Collider2D[32];
        public event Action Respawned;
        public event Action SpawnPointChanged;
        public Transform SpawnPoint => spawnPoint;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            capsule = GetComponent<CapsuleCollider2D>();
            movement = GetComponent<OrionController>();
            health = GetComponent<OrionHealth>();
            initialPosition = body.position;
        }

        // Checkpoints update the respawn point independently of the fall zone.
        public void SetSpawnPoint(Transform point) { spawnPoint = point; SpawnPointChanged?.Invoke(); }
        public void RequestFallRespawn(Transform destination = null)
        {
            if (!isActiveAndEnabled || pending || Time.time < nextAllowedTime || (health != null && health.IsDead)) return;
            // A fall during contact invulnerability still returns the player to safety.
            if (health != null) health.TakeDamage(1, true);
            if (health == null || !health.IsDead) RequestRespawn(destination);
        }
        public void RequestRespawn(Transform destination = null)
        {
            if (!isActiveAndEnabled || pending || Time.time < nextAllowedTime || (health != null && health.IsDead)) return;
            requestedDestination = destination;
            pending = true;
        }

        private void FixedUpdate()
        {
            if (restoreInterpolation)
            {
                body.interpolation = interpolation;
                restoreInterpolation = false;
            }
            if (!pending || (health != null && health.IsDead)) return;
            pending = false;
            nextAllowedTime = Time.time + cooldown;
            Vector2 desired = requestedDestination != null ? (Vector2)requestedDestination.position :
                spawnPoint != null ? (Vector2)spawnPoint.position : initialPosition;
            Physics2D.SyncTransforms();
            if (!TryFindSafePosition(desired, out Vector2 safe) &&
                !TryFindSafePosition(initialPosition, out safe))
            {
                if (!reportedBlocked) Debug.LogWarning("Respawn blocked: no supported, obstacle-free spawn position found.", this);
                reportedBlocked = true;
                return;
            }
            reportedBlocked = false;
            interpolation = body.interpolation;
            body.interpolation = RigidbodyInterpolation2D.None;
            restoreInterpolation = true;
            movement.ResetMovementState();
            body.rotation = 0;
            body.position = safe;
            transform.SetPositionAndRotation(new Vector3(safe.x, safe.y, transform.position.z), Quaternion.identity);
            body.WakeUp();
            Physics2D.SyncTransforms();
            if (followCamera != null) followCamera.SnapToTarget();
            Respawned?.Invoke();
        }

        public bool TryFindSafePosition(Vector2 desired, out Vector2 safe)
        {
            if (capsule == null) capsule = GetComponent<CapsuleCollider2D>();
            Vector2 scale = new Vector2(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y));
            Vector2 size = Vector2.Scale(capsule.size, scale);
            Vector2 offset = Vector2.Scale(capsule.offset, scale);
            PhysicsScene2D physics = gameObject.scene.GetPhysicsScene2D();
            var filter = new ContactFilter2D { useTriggers = true, useLayerMask = true, layerMask = solidLayers };
            float step = Mathf.Max(0.05f, safeSearchStep);
            for (float lift = 0; lift <= safeSearchHeight + 0.001f; lift += step)
            {
                Vector2 candidate = desired + Vector2.up * lift;
                Vector2 center = candidate + offset;
                int count = physics.OverlapCapsule(center, size, capsule.direction, 0, filter, overlaps);
                bool blocked = count == overlaps.Length;
                for (int i = 0; i < count; i++)
                {
                    Collider2D other = overlaps[i];
                    if (other == capsule || other.transform.IsChildOf(transform)) continue;
                    if (!other.isTrigger || other.GetComponent<RespawnZone2D>() != null || other.GetComponent<OrionLadder>() != null ||
                        other.GetComponentInParent<LostInSpace.Environment.ContactDamage2D>() != null ||
                        other.GetComponentInParent<RespawnHazard2D>() != null)
                        blocked = true;
                }
                // Three foot probes require a sufficiently broad supported landing.
                bool supported = true;
                for (int i = -1; i <= 1; i++)
                {
                    Vector2 foot = center + new Vector2(i * size.x * 0.3f, -size.y * 0.5f + 0.02f);
                    var supportFilter = new ContactFilter2D { useTriggers = false, useLayerMask = true, layerMask = groundLayers };
                    var hits = supportHits;
                    int hitCount = physics.Raycast(foot, Vector2.down, supportDistance + 0.02f, supportFilter, hits);
                    bool found = false;
                    for (int h = 0; h < hitCount; h++)
                        if (hits[h].collider != capsule && hits[h].normal.y >= 0.65f &&
                            hits[h].collider.GetComponentInParent<LostInSpace.Environment.MovingPlatform2D>() == null &&
                            hits[h].collider.GetComponentInParent<RespawnHazard2D>() == null &&
                            hits[h].collider.GetComponentInParent<LostInSpace.Environment.ContactDamage2D>() == null) found = true;
                    supported &= found;
                }
                if (!blocked && supported) { safe = candidate; return true; }
            }
            safe = default;
            return false;
        }
        private readonly RaycastHit2D[] supportHits = new RaycastHit2D[8];

        private void OnDisable()
        {
            pending = false;
            if (body != null && restoreInterpolation) body.interpolation = interpolation;
            restoreInterpolation = false;
        }
    }
}

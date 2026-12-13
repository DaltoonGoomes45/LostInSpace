using LostInSpace.Player;
using UnityEngine;
namespace LostInSpace.Enemies
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public sealed class EnergyProjectile2D : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float speed = 8;
        [SerializeField, Min(.1f)] private float range = 16;
        private float travelled;
        private Collider2D owner;
        public LayerMask Obstacles => obstacleLayers;
        [SerializeField, Min(0.1f)] private float lifetime = 4;
        [SerializeField, Min(1)] private int damage = 1;
        [SerializeField] private LayerMask obstacleLayers;
        [SerializeField] private LayerMask playerLayers;
        private Rigidbody2D body;
        private BoxCollider2D shape;
        private Vector2 direction = Vector2.right;
        private float age;
        private bool consumed;
        private readonly RaycastHit2D[] hits = new RaycastHit2D[16];
        public bool Consumed => consumed;
        public float Speed => speed;
        private void Awake() { body = GetComponent<Rigidbody2D>(); shape = GetComponent<BoxCollider2D>(); }
        public void Launch(Vector2 value, Collider2D source = null)
        {
            owner = source;
            direction = value.sqrMagnitude > 0.0001f ? value.normalized : Vector2.right;
            transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
        }
        private void FixedUpdate()
        {
            if (consumed) return;
            age += Time.fixedDeltaTime;
            if (age >= lifetime) { Consume(); return; }
            float distance = Mathf.Min(speed * Time.fixedDeltaTime, range - travelled);
            if (distance <= .00001f) { Consume(); return; }
            travelled += distance;
            var filter = new ContactFilter2D { useTriggers = true, useLayerMask = true, layerMask = obstacleLayers.value | playerLayers.value };
            int count = shape.Cast(direction, filter, hits, distance);
            Collider2D closest = null;
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
                if (hits[i].distance < nearest && IsTarget(hits[i].collider)) { closest = hits[i].collider; nearest = hits[i].distance; }
            if (closest != null) { Hit(closest); return; }
            body.MovePosition(body.position + direction * distance);
        }
        private bool IsTarget(Collider2D other)
        {
            if (other == owner) return false;
            return (!other.isTrigger && (obstacleLayers.value & (1 << other.gameObject.layer)) != 0) ||
                (other.attachedRigidbody != null && other.attachedRigidbody.GetComponent<OrionHealth>() != null);
        }
        private void OnTriggerEnter2D(Collider2D other) { if (IsTarget(other)) Hit(other); }
        private void Hit(Collider2D other)
        {
            if (consumed || Time.timeScale <= 0) return;
            // Consume first, even if the player is invulnerable or has several colliders.
            Consume();
            if (other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent<OrionHealth>(out var health)) health.TakeDamage(damage);
        }
        private void Consume()
        {
            consumed = true;
            shape.enabled = false;
            body.linearVelocity = Vector2.zero;
            Destroy(gameObject);
        }
    }
}

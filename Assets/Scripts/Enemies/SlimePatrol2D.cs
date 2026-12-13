using UnityEngine;
namespace LostInSpace.Enemies
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public sealed class SlimePatrol2D : MonoBehaviour
    {
        [SerializeField, Min(0)] private float speed = 2;
        [SerializeField] private LayerMask groundLayers;
        [SerializeField] private bool startFacingRight = true;
        [SerializeField, Min(0.01f)] private float edgeLookAhead = 0.08f;
        [SerializeField, Min(0.05f)] private float groundProbeDepth = 0.35f;
        private Rigidbody2D body;
        private BoxCollider2D shape;
        private SpriteRenderer visual;
        private int direction;
        private readonly RaycastHit2D[] hits = new RaycastHit2D[8];
        public int Direction => direction;
        public int WallTurns { get; private set; }
        public int EdgeTurns { get; private set; }
        private void Awake()
        {
            body = GetComponent<Rigidbody2D>(); shape = GetComponent<BoxCollider2D>(); visual = GetComponent<SpriteRenderer>();
            direction = startFacingRight ? 1 : -1;
        }
        private void FixedUpdate()
        {
            float distance = Mathf.Max(0, speed) * Time.fixedDeltaTime;
            var filter = new ContactFilter2D { useLayerMask = true, layerMask = groundLayers, useTriggers = false };
            int count = shape.Cast(Vector2.right * direction, filter, hits, distance + edgeLookAhead);
            bool wall = false;
            for (int i = 0; i < count; i++) if (hits[i].normal.x * direction < -0.5f) wall = true;
            Bounds bounds = shape.bounds;
            Vector2 foot = new Vector2(bounds.center.x + direction * (bounds.extents.x + distance + edgeLookAhead), bounds.min.y + 0.08f);
            count = Physics2D.Raycast(foot, Vector2.down, filter, hits, groundProbeDepth);
            bool supported = false;
            for (int i = 0; i < count; i++) if (hits[i].normal.y > 0.65f) supported = true;
            if (wall || !supported)
            {
                if (wall) WallTurns++; else EdgeTurns++;
                direction *= -1;
                body.linearVelocity = Vector2.zero;
            }
            else body.MovePosition(body.position + Vector2.right * (direction * distance));
            visual.flipX = direction < 0;
        }
        private void OnDisable() { if (body != null) body.linearVelocity = Vector2.zero; }
    }
}

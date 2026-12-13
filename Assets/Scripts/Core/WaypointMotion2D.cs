using UnityEngine;
namespace LostInSpace.Core
{
    [DefaultExecutionOrder(-200)]
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class WaypointMotion2D : MonoBehaviour
    {
        [Tooltip("World-axis offsets from the starting position; independent of the moving Transform.")]
        [SerializeField] private Vector2[] points = { Vector2.zero, new Vector2(4, 0) };
        [SerializeField, Min(0)] private float speed = 2;
        [SerializeField, Min(0)] private float endpointWait = 0.5f;
        private Rigidbody2D body;
        private Vector2 origin;
        private int targetIndex = 1;
        private int step = 1;
        private float waitRemaining;
        public Vector2 Velocity { get; private set; }
        public Vector2 Origin => origin;
        public float Speed => speed;
        private void Awake() { body = GetComponent<Rigidbody2D>(); origin = body.position; }
        private void FixedUpdate()
        {
            Velocity = Vector2.zero;
            if (points == null || points.Length < 2 || speed <= 0) return;
            if (waitRemaining > 0) { waitRemaining -= Time.fixedDeltaTime; body.linearVelocity = Vector2.zero; return; }
            targetIndex = Mathf.Clamp(targetIndex, 0, points.Length - 1);
            Vector2 next = Vector2.MoveTowards(body.position, origin + points[targetIndex], speed * Time.fixedDeltaTime);
            Velocity = (next - body.position) / Time.fixedDeltaTime;
            body.MovePosition(next);
            if (Vector2.SqrMagnitude(next - origin - points[targetIndex]) < 0.000001f)
            {
                if (targetIndex == points.Length - 1) step = -1;
                else if (targetIndex == 0) step = 1;
                targetIndex += step;
                waitRemaining = endpointWait;
            }
        }
        private void OnDisable() { Velocity = Vector2.zero; if (body != null) body.linearVelocity = Vector2.zero; }
        private void OnDrawGizmosSelected()
        {
            if (points == null || points.Length < 2) return;
            Vector2 start = Application.isPlaying ? origin : (Vector2)transform.position;
            Gizmos.color = Color.cyan;
            for (int i = 0; i < points.Length; i++)
            {
                Gizmos.DrawWireSphere(start + points[i], 0.15f);
                if (i > 0) Gizmos.DrawLine(start + points[i - 1], start + points[i]);
            }
        }
    }
}

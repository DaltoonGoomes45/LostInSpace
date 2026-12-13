using UnityEngine;

namespace LostInSpace.Core
{
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFollow2D : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector2 offset = new Vector2(0, 1);
        [SerializeField, Min(0)] private float smoothTime = 0.15f;
        [SerializeField, Min(0)] private float lookAheadDistance = 1.5f;
        [SerializeField, Min(0)] private float lookAheadSmoothTime = 0.15f;
        [SerializeField, Min(0)] private float directionSpeedThreshold = 0.1f;
        [Tooltip("World edges, including the full camera viewport at the current aspect ratio.")]
        [SerializeField] private bool useBounds = true;
        [SerializeField] private Vector2 minimum = new Vector2(-8, -6);
        [SerializeField] private Vector2 maximum = new Vector2(70, 20);

        private Camera view;
        private Vector2 velocity;
        private Vector2 previousTarget;
        private float lead;
        private float desiredLead;
        private float leadVelocity;
        public Transform Target => target;

        private void Awake() { view = GetComponent<Camera>(); }
        private void Start() { SnapToTarget(); }

        public void SetTarget(Transform value)
        {
            target = value;
            SnapToTarget();
        }

        public void SnapToTarget()
        {
            if (target == null) return;
            if (view == null) view = GetComponent<Camera>();
            velocity = Vector2.zero;
            lead = desiredLead = leadVelocity = 0;
            previousTarget = target.position;
            SetPosition(Constrain((Vector2)target.position + offset));
        }

        private void LateUpdate()
        {
            if (target == null || Time.deltaTime <= 0) return;
            // The Rigidbody2D interpolated Transform is sampled after rendering updates.
            Vector2 current = target.position;
            float horizontalSpeed = (current.x - previousTarget.x) / Time.deltaTime;
            if (Mathf.Abs(horizontalSpeed) > directionSpeedThreshold)
                desiredLead = Mathf.Sign(horizontalSpeed) * lookAheadDistance;
            previousTarget = current;
            lead = Mathf.SmoothDamp(lead, desiredLead, ref leadVelocity,
                lookAheadSmoothTime, Mathf.Infinity, Time.deltaTime);
            Vector2 desired = Constrain(current + offset + Vector2.right * lead);
            Vector2 next = Vector2.SmoothDamp(transform.position, desired, ref velocity,
                smoothTime, Mathf.Infinity, Time.deltaTime);
            Vector2 bounded = Constrain(next);
            if (!Mathf.Approximately(next.x, bounded.x)) velocity.x = 0;
            if (!Mathf.Approximately(next.y, bounded.y)) velocity.y = 0;
            SetPosition(bounded);
        }

        public Vector2 Constrain(Vector2 position)
        {
            if (!useBounds) return position;
            if (view == null) view = GetComponent<Camera>();
            float halfHeight = view.orthographicSize;
            float halfWidth = halfHeight * view.aspect;
            return new Vector2(ClampAxis(position.x, minimum.x, maximum.x, halfWidth),
                ClampAxis(position.y, minimum.y, maximum.y, halfHeight));
        }

        private static float ClampAxis(float value, float min, float max, float extent)
        {
            float low = Mathf.Min(min, max), high = Mathf.Max(min, max);
            // If the viewport is larger than the region, center instead of oscillating.
            return high - low <= extent * 2 ? (low + high) * 0.5f : Mathf.Clamp(value, low + extent, high - extent);
        }

        private void SetPosition(Vector2 position)
        {
            transform.position = new Vector3(position.x, position.y, transform.position.z);
        }

        private void OnDrawGizmosSelected()
        {
            if (!useBounds) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube((minimum + maximum) * 0.5f, maximum - minimum);
        }
    }
}

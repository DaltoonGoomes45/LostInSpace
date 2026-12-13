using LostInSpace.Core;
using UnityEngine;
namespace LostInSpace.Enemies
{
    [RequireComponent(typeof(WaypointMotion2D), typeof(SpriteRenderer))]
    public sealed class DronePatrol2D : MonoBehaviour
    {
        private WaypointMotion2D motion;
        private SpriteRenderer visual;
        private void Awake() { motion = GetComponent<WaypointMotion2D>(); visual = GetComponent<SpriteRenderer>(); }
        private void LateUpdate()
        {
            if (Time.deltaTime <= 0) return;
            if (Mathf.Abs(motion.Velocity.x) > 0.01f) visual.flipX = motion.Velocity.x < 0;
            visual.color = Color.Lerp(Color.white, new Color(0.65f, 0.85f, 1), 0.5f + 0.5f * Mathf.Sin(Time.time * 4));
        }
    }
}

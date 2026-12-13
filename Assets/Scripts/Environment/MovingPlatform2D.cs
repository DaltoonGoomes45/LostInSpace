using LostInSpace.Core;
using UnityEngine;
namespace LostInSpace.Environment
{
    [RequireComponent(typeof(WaypointMotion2D), typeof(BoxCollider2D))]
    public sealed class MovingPlatform2D : MonoBehaviour
    {
        private WaypointMotion2D motion;
        public Vector2 Velocity => motion != null && motion.isActiveAndEnabled ? motion.Velocity : Vector2.zero;
        private void Awake() { motion = GetComponent<WaypointMotion2D>(); }
    }
}

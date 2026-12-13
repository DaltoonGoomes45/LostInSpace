using LostInSpace.Player;
using UnityEngine;

namespace LostInSpace.Core
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class RespawnZone2D : MonoBehaviour
    {
        [Tooltip("Optional destination override. Empty uses the player's current spawn point.")]
        [SerializeField] private Transform destination;
        private void Reset() { GetComponent<BoxCollider2D>().isTrigger = true; }
        private void OnTriggerEnter2D(Collider2D other) { Request(other); }
        private void OnTriggerStay2D(Collider2D other) { Request(other); }
        private void Request(Collider2D other)
        {
            if (other.attachedRigidbody != null &&
                other.attachedRigidbody.TryGetComponent<OrionRespawn>(out var respawn))
                respawn.RequestFallRespawn(destination);
        }
        private void OnDrawGizmos()
        {
            var box = GetComponent<BoxCollider2D>();
            if (box == null) return;
            Gizmos.color = new Color(1, 0.2f, 0.2f, 0.35f);
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.DrawCube(box.offset, box.size);
            Gizmos.matrix = Matrix4x4.identity;
        }
    }
}

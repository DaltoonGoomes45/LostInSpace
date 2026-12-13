using LostInSpace.Core;
using LostInSpace.Player;
using UnityEngine;
namespace LostInSpace.Environment
{
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public sealed class Checkpoint2D : MonoBehaviour
    {
        [SerializeField] private Transform safeSpawn;
        [SerializeField] private GameplaySession session;
        [SerializeField] private Color inactiveColor = new Color(1, 0.65f, 0.15f);
        [SerializeField] private Color activeColor = new Color(0.2f, 1, 0.5f);
        private OrionRespawn trackedPlayer;
        public bool IsActive => trackedPlayer != null && trackedPlayer.SpawnPoint == safeSpawn;
        public Transform SafeSpawn => safeSpawn;
        private void OnEnable() { GetComponent<SpriteRenderer>().color = inactiveColor; }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent<OrionRespawn>(out var respawn)) Activate(respawn);
        }
        public bool Activate(OrionRespawn respawn)
        {
            if (session == null || session.IsGameOver || respawn == null ||
                respawn.GetComponent<OrionHealth>() != session.Player || safeSpawn == null) return false;
            Physics2D.SyncTransforms();
            if (!respawn.TryFindSafePosition(safeSpawn.position, out var safe) ||
                Vector2.Distance(safe, safeSpawn.position) > 0.05f) return false;
            if (trackedPlayer == null) { trackedPlayer = respawn; trackedPlayer.SpawnPointChanged += Refresh; }
            if (respawn.SpawnPoint != safeSpawn) SignalAudio.Play(Cue.Beacon);
            respawn.SetSpawnPoint(safeSpawn);
            Refresh();
            return true;
        }
        private void Refresh() { GetComponent<SpriteRenderer>().color = IsActive ? activeColor : inactiveColor; }
        private void OnDisable() { if (trackedPlayer != null) trackedPlayer.SpawnPointChanged -= Refresh; trackedPlayer = null; }
    }
}

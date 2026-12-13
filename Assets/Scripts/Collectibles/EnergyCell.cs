using LostInSpace.Core;
using LostInSpace.Player;
using UnityEngine;
namespace LostInSpace.Collectibles
{
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public sealed class EnergyCell : MonoBehaviour
    {
        [SerializeField, Min(0)] private int points = 100;
        [SerializeField] private string persistentId;
        [SerializeField] private GameplaySession session;
        private bool collected;
        private Vector3 baseScale;
        public string PersistentId => persistentId;
        private void Awake() { baseScale = transform.localScale; }
        private void Start()
        {
            if (session != null && session.Progress.Contains(persistentId)) gameObject.SetActive(false);
        }
        private void Update()
        {
            transform.localScale = baseScale * (1 + 0.08f * Mathf.Sin(Time.time * 4));
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent<OrionHealth>(out var player)) TryCollect(player);
        }
        public bool TryCollect(OrionHealth player)
        {
            if (collected || session == null || player != session.Player || player.IsDead ||
                !session.Collect(persistentId, points)) return false;
            collected = true;
            gameObject.SetActive(false);
            return true;
        }
    }
}

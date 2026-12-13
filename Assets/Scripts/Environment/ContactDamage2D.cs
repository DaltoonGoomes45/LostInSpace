using LostInSpace.Player;
using UnityEngine;
namespace LostInSpace.Environment
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class ContactDamage2D : MonoBehaviour
    {
        [SerializeField, Min(1)] private int damage = 1;
        public bool DamageEnabled { get; set; } = true;
        private void Reset() { GetComponent<BoxCollider2D>().isTrigger = true; }
        private void OnTriggerEnter2D(Collider2D other) { Apply(other); }
        private void OnTriggerStay2D(Collider2D other) { Apply(other); }
        private void OnCollisionEnter2D(Collision2D other) { Apply(other.collider); }
        private void OnCollisionStay2D(Collision2D other) { Apply(other.collider); }
        private void Apply(Collider2D other)
        {
            if (!isActiveAndEnabled || !DamageEnabled || Time.timeScale <= 0) return;
            if (other.attachedRigidbody != null && other.attachedRigidbody.TryGetComponent<OrionHealth>(out var health))
                health.TakeDamage(damage);
        }
    }
}

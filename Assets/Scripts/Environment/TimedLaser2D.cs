using UnityEngine;
namespace LostInSpace.Environment
{
    [RequireComponent(typeof(ContactDamage2D), typeof(SpriteRenderer))]
    public sealed class TimedLaser2D : MonoBehaviour
    {
        [SerializeField, Min(0.05f)] private float activeDuration = 2;
        [SerializeField, Min(0.05f)] private float inactiveDuration = 2.5f;
        [SerializeField, Min(0)] private float warningDuration = 0.5f;
        [SerializeField] private bool startsActive;
        private ContactDamage2D damage;
        private SpriteRenderer visual;
        private float elapsed;
        public bool IsActive { get; private set; }
        public bool IsWarning { get; private set; }
        private void Awake() { damage = GetComponent<ContactDamage2D>(); visual = GetComponent<SpriteRenderer>(); }
        private void OnEnable() { elapsed = 0; IsActive = startsActive; Refresh(); }
        private void Update()
        {
            if (Time.deltaTime <= 0) return;
            elapsed += Time.deltaTime;
            float duration = Mathf.Max(0.05f, IsActive ? activeDuration : inactiveDuration);
            if (elapsed >= duration) { elapsed = 0; IsActive = !IsActive; }
            Refresh();
        }
        private void Refresh()
        {
            IsWarning = !IsActive && elapsed >= Mathf.Max(0.05f, inactiveDuration) - Mathf.Clamp(warningDuration, 0, inactiveDuration);
            damage.DamageEnabled = IsActive;
            visual.color = IsActive ? new Color(1, 0.12f, 0.25f, 1) :
                IsWarning ? new Color(1, 0.75f, 0.12f, 0.8f) : new Color(0.25f, 0.8f, 1, 0.15f);
        }
        private void OnDisable() { if (damage != null) damage.DamageEnabled = false; }
    }
}

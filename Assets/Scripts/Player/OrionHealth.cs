using System;
using UnityEngine;

namespace LostInSpace.Player
{
    [DisallowMultipleComponent]
    public sealed class OrionHealth : MonoBehaviour
    {
        [SerializeField, Min(1)] private int maximumLives = 3;
        [SerializeField, Min(1)] private int initialLives = 3;
        [SerializeField, Min(0)] private float invulnerabilityDuration = 1.5f;
        [SerializeField] private SpriteRenderer visual;
        private float invulnerableUntil;
        private Color originalColor;
        public int Lives { get; private set; }
        public int MaximumLives => maximumLives;
        public bool IsDead => Lives == 0;
        public bool IsInvulnerable => Time.time < invulnerableUntil;
        public event Action<int, int> LivesChanged;
        public event Action Died;
        private void Awake()
        {
            if (visual == null) visual = GetComponent<SpriteRenderer>();
            if (visual != null) originalColor = visual.color;
            Lives = Mathf.Clamp(initialLives, 1, Mathf.Max(1, maximumLives));
        }
        public bool TakeDamage(int amount = 1, bool fall = false)
        {
            if (amount <= 0 || IsDead || IsInvulnerable || !isActiveAndEnabled) return false;
            Lives = Mathf.Max(0, Lives - amount);
            invulnerableUntil = Time.time + invulnerabilityDuration;
            LostInSpace.Core.SignalAudio.Play(fall ? LostInSpace.Core.Cue.Fall : LostInSpace.Core.Cue.Hurt);
            LivesChanged?.Invoke(Lives, maximumLives);
            if (IsDead) Died?.Invoke();
            return true;
        }
        private void Update()
        {
            if (visual == null) return;
            Color color = originalColor;
            if (!IsDead && IsInvulnerable && Mathf.FloorToInt(Time.time * 12) % 2 == 0) color.a *= 0.2f;
            visual.color = color;
        }
        private void OnDisable() { if (visual != null) visual.color = originalColor; }
        private void OnValidate()
        {
            maximumLives = Mathf.Max(1, maximumLives);
            initialLives = Mathf.Clamp(initialLives, 1, maximumLives);
        }
    }
}

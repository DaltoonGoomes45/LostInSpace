using System.Collections.Generic;
using LostInSpace.Core;
using UnityEngine;
namespace LostInSpace.Enemies
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class Sentry2D : MonoBehaviour
    {
        [SerializeField] private GameplaySession session;
        [SerializeField] private Camera relevanceCamera; // Retained for existing scene bindings.
        [SerializeField] private EnergyProjectile2D projectilePrefab;
        [SerializeField] private Vector2 direction = Vector2.left;
        [SerializeField, Min(0)] private float muzzleDistance = 0.8f;
        [SerializeField, Min(0.1f)] private float fireInterval = 2.5f;
        [SerializeField, Min(0)] private float warningDuration = 0.5f;
        [SerializeField, Min(1)] private float relevanceRadius = 12;
        [SerializeField, Min(1)] private int maximumLiveProjectiles = 2;
        private readonly List<EnergyProjectile2D> projectiles = new List<EnergyProjectile2D>();
        private SpriteRenderer visual;
        private float elapsed;
        public bool IsWarning { get; private set; }
        public int ShotsFired { get; private set; }
        public int LiveProjectiles { get { projectiles.RemoveAll(p => p == null); return projectiles.Count; } }
        private void Awake() { visual = GetComponent<SpriteRenderer>(); }
        private readonly RaycastHit2D[] sight = new RaycastHit2D[16];
        private bool IsRelevant()
        {
            if (!session || session.IsGameOver || !projectilePrefab) return false;
            Vector2 delta = session.Player.transform.position - transform.position;
            if (delta.sqrMagnitude > relevanceRadius * relevanceRadius || delta.sqrMagnitude < .0001f) return false;
            direction = delta.normalized;
            var filter = new ContactFilter2D { useTriggers=false, useLayerMask=true, layerMask=projectilePrefab.Obstacles };
            int count = Physics2D.Raycast(transform.position,direction,filter,sight,delta.magnitude);
            for (int i=0;i<count;i++)
                if (!sight[i].transform.IsChildOf(transform)) return false;
            return count < sight.Length;
        }
        private void Update()
        {
            if (Time.deltaTime <= 0) return;
            if (!IsRelevant() || LiveProjectiles >= Mathf.Max(1, maximumLiveProjectiles)) { elapsed = 0; SetWarning(false); return; }
            elapsed += Time.deltaTime;
            float interval = Mathf.Max(0.1f, fireInterval);
            SetWarning(elapsed >= interval - Mathf.Clamp(warningDuration, 0, interval));
            if (elapsed < interval) return;
            Vector2 aim = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector2.left;
            var projectile = Instantiate(projectilePrefab, (Vector2)transform.position + aim * Mathf.Min(muzzleDistance, Vector2.Distance(transform.position,session.Player.transform.position)*.5f), Quaternion.identity);
            projectile.Launch(aim, GetComponent<Collider2D>());
            projectiles.Add(projectile);
            ShotsFired++;
            SignalAudio.Play(Cue.Shot);
            elapsed = 0;
            SetWarning(false);
        }
        private void SetWarning(bool warning)
        {
            IsWarning = warning;
            visual.color = warning ? new Color(1, 0.35f, 0.25f) : Color.white;
            if (Mathf.Abs(direction.x) > 0.01f) visual.flipX = direction.x > 0;
        }
    }
}

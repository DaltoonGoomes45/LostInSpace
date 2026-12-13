using UnityEngine;
using LostInSpace.Enemies;
using LostInSpace.Player;
namespace LostInSpace.Environment
{
    [RequireComponent(typeof(Animator))]
    public sealed class SignalPose : MonoBehaviour
    {
        Animator animator;
        OrionController player;
        OrionInput input;
        OrionHealth health;
        Rigidbody2D body;
        Sentry2D tower;
        SlimePatrol2D slime;
        int shots;
        float flash;
        void Awake()
        {
            animator = GetComponent<Animator>();
            player = GetComponent<OrionController>();
            input = GetComponent<OrionInput>();
            health = GetComponent<OrionHealth>();
            body = GetComponent<Rigidbody2D>();
            tower = GetComponent<Sentry2D>();
            slime = GetComponent<SlimePatrol2D>();
        }
        void OnEnable() { if (health) health.LivesChanged += Hurt; }
        void OnDisable() { if (health) health.LivesChanged -= Hurt; }
        void Hurt(int lives,int max) => flash = Time.time + .28f;
        void Update()
        {
            if (Time.deltaTime <= 0) return;
            int pose;
            if (player)
                pose = Time.time < flash ? 6 : player.IsClimbing ? 5 :
                    !player.IsGrounded ? (body.linearVelocity.y > 0 ? 3 : 4) :
                    Mathf.Abs(input.Horizontal) < .1f ? 0 : input.Running ? 2 : 1;
            else if (tower)
            {
                if (shots != tower.ShotsFired) { shots = tower.ShotsFired; flash = Time.time + .18f; }
                pose = Time.time < flash ? 2 : tower.IsWarning ? 1 : 0;
            }
            else pose = body.linearVelocity.sqrMagnitude > .01f && (!slime || slime.enabled) ? 1 : 0;
            animator.SetInteger("Pose",pose);
        }
    }
}

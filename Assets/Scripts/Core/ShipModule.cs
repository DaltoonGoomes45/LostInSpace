using UnityEngine;
namespace LostInSpace.Core
{
    public sealed class ShipModule : MonoBehaviour
    {
        public GameplaySession session;
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.attachedRigidbody && other.attachedRigidbody.gameObject == session.Player.gameObject)
                session.Complete();
        }
    }
}

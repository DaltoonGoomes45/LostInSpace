using UnityEngine;

namespace LostInSpace.Player
{
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class OrionLadder : MonoBehaviour
    {
        private void Reset() { GetComponent<BoxCollider2D>().isTrigger = true; }
    }
}

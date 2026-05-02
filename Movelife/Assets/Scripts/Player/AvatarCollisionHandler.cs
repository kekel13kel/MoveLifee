using Movelife.Core;
using UnityEngine;

namespace Movelife.Player
{
    public sealed class AvatarCollisionHandler : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Collectible"))
            {
                GameManager.Instance?.CollectItem();
                Destroy(other.gameObject);
                return;
            }

            if (other.CompareTag("Obstacle"))
            {
                GameManager.Instance?.LoseLife();
                Destroy(other.gameObject);
            }
        }
    }
}

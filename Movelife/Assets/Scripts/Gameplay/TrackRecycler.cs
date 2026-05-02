using UnityEngine;

namespace Movelife.Gameplay
{
    public sealed class TrackRecycler : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private float segmentLength = 24f;
        [SerializeField] private float recycleBehindDistance = 18f;

        private void Update()
        {
            if (player == null)
            {
                return;
            }

            foreach (Transform child in transform)
            {
                if (player.position.z - child.position.z > recycleBehindDistance)
                {
                    child.position += Vector3.forward * segmentLength * transform.childCount;
                }
            }
        }
    }
}

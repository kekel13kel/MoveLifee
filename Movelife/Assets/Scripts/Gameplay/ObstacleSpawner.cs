using Movelife.Core;
using UnityEngine;

namespace Movelife.Gameplay
{
    public sealed class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private GameObject obstaclePrefab;
        [SerializeField] private GameObject collectiblePrefab;
        [SerializeField] private float laneDistance = 2.3f;
        [SerializeField] private float spawnDistance = 38f;
        [SerializeField] private float spawnInterval = 2.4f;

        private float timer;

        private void Update()
        {
            if (player == null || GameManager.Instance == null || !GameManager.Instance.IsPlaying)
            {
                return;
            }

            timer -= Time.deltaTime;
            if (timer > 0f)
            {
                return;
            }

            timer = spawnInterval;
            SpawnNext();
        }

        private void SpawnNext()
        {
            bool collectible = Random.value > 0.35f;
            GameObject prefab = collectible ? collectiblePrefab : obstaclePrefab;
            if (prefab == null)
            {
                return;
            }

            int lane = Random.Range(-1, 2);
            Vector3 position = new Vector3(lane * laneDistance, collectible ? 1.2f : 0.55f, player.position.z + spawnDistance);
            GameObject spawned = Instantiate(prefab, position, Quaternion.identity);
            Destroy(spawned, 45f);
        }
    }
}

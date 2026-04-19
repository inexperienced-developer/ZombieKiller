using System.Collections.Generic;
using UnityEngine;

namespace RaceForTheCure.Sandbox.Pickups
{
    /// <summary>
    /// Scene-resident spawner that, on Start, finds every <see cref="PickupMarker"/> in the
    /// scene and instantiates its prefab at the marker's pose. <see cref="Respawn"/> destroys the
    /// tracked instances and respawns fresh ones -- destroy-and-reinstantiate semantics, no pooling.
    /// </summary>
    public class PickupSpawner : MonoBehaviour
    {
        private readonly List<GameObject> _spawnedInstances = new List<GameObject>();

        public int SpawnedCount => _spawnedInstances.Count;
        public IReadOnlyList<GameObject> SpawnedInstances => _spawnedInstances;

        private void Start() => Respawn();

        public void Respawn()
        {
            DestroyTrackedInstances();
            SpawnFromMarkers();
        }

        private void DestroyTrackedInstances()
        {
            for (int i = 0; i < _spawnedInstances.Count; i++)
            {
                GameObject instance = _spawnedInstances[i];
                if (instance != null) Destroy(instance);
            }
            _spawnedInstances.Clear();
        }

        private void SpawnFromMarkers()
        {
            PickupMarker[] markers = FindObjectsByType<PickupMarker>(FindObjectsSortMode.None);
            for (int i = 0; i < markers.Length; i++)
            {
                TrySpawnAtMarker(markers[i]);
            }
        }

        private void TrySpawnAtMarker(PickupMarker marker)
        {
            if (marker == null) return;

            if (marker.Definition == null)
            {
                Debug.LogWarning($"PickupSpawner: marker '{marker.name}' has no PickupDefinition assigned; skipping.", marker);
                return;
            }

            PickupDefinition definition = marker.Definition;
            if (definition.Prefab == null)
            {
                Debug.LogWarning($"PickupSpawner: PickupDefinition '{definition.name}' referenced by marker '{marker.name}' has no prefab; skipping.", marker);
                return;
            }

            GameObject instance = Instantiate(definition.Prefab, marker.Position, marker.Rotation);
            _spawnedInstances.Add(instance);
        }
    }
}

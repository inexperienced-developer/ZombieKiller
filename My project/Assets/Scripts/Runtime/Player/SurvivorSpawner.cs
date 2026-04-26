using RaceForTheCure.Sandbox;
using UnityEngine;

namespace RaceForTheCure.Player
{
    /// <summary>
    /// Spawns the player prefab at the first SurvivorSpawnAnchor in the active scene on Start.
    /// </summary>
    public class SurvivorSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject _playerPrefab;

        private void Start()
        {
            if (_playerPrefab == null)
            {
                Debug.LogError($"{nameof(SurvivorSpawner)} on {name} has no player prefab assigned.");
                return;
            }

            SurvivorSpawnAnchor anchor = FindFirstObjectByType<SurvivorSpawnAnchor>();
            if (anchor == null)
            {
                Debug.LogError($"{nameof(SurvivorSpawner)} on {name} found no SurvivorSpawnAnchor in the scene.");
                return;
            }

            Instantiate(_playerPrefab, anchor.SpawnPosition, anchor.SpawnRotation);
        }
    }
}

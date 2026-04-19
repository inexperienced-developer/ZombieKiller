using RaceForTheCure.Input;
using RaceForTheCure.Sandbox.Pickups;
using RaceForTheCure.ScriptableObjects.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RaceForTheCure.Sandbox
{
    /// <summary>
    /// Reloads the active scene when the Developer.RestartScene input action fires.
    /// Lives on the map, not the player -- works whether or not a player exists.
    /// </summary>
    [RequireComponent(typeof(PickupSpawner))]
    public class RestartTrigger : MonoBehaviour
    {
        [Tooltip("Shared input channel asset. All input consumers should reference the same channel so rebinds propagate.")]
        [SerializeField] private InputChannel _inputChannel;
        private InputChannel InputChannel
        {
            get
            {
                if (_inputChannel == null) _inputChannel = SOLoader.TryGetSO(SOConstants.INPUT_CHANNEL) as InputChannel;
                return _inputChannel;
            }
        }

        private PickupSpawner _spawner;
        private bool _inputEnabled = true;

        private void Awake() => _spawner = GetComponent<PickupSpawner>();

        private void OnEnable()
        {
            if (InputChannel == null)
            {
                Debug.LogError("RestartTrigger couldn't find InputChannel SO. Make sure it exists in Resources and is referenced by this component.");
                _inputEnabled = false;
            }
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void Update()
        {
            if (!_inputEnabled) return;
            if (InputChannel.Developer.RestartScene.triggered) Restart();
            if (InputChannel.Developer.ResetPickups.triggered) _spawner.Respawn();
        }
#endif

        private void Restart()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(activeScene.buildIndex);
        }
    }
}

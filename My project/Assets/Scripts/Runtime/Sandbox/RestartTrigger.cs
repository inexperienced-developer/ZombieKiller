using RaceForTheCure.Input;
using RaceForTheCure.ScriptableObjects.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RaceForTheCure.Sandbox
{
    /// <summary>
    /// Reloads the active scene when the Restart input action fires.
    /// Lives on the map, not the player -- works whether or not a player exists.
    /// </summary>
    public class RestartTrigger : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Shared input channel asset. All input consumers should reference the same channel so rebinds propagate.")]
        private InputChannel _inputChannel;
        private InputChannel InputChannel
        {
            get
            {
                if (_inputChannel == null) _inputChannel = SOLoader.TryGetSO(SOConstants.INPUT_CHANNEL) as InputChannel;
                return _inputChannel;
            }
        }
        private bool _inputEnabled = true;

        private void Awake()
        {
            if (InputChannel == null)
            {
                Debug.LogError("RestartTrigger couldn't find InputChannel SO. Make sure it exists in Resources and is referenced by this component.");
                _inputEnabled = false;
            }
        }

        private void Update()
        {
            if (!_inputEnabled) return;
            if (InputChannel.Player.Restart.triggered) Restart();
        }

        private void Restart()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(activeScene.buildIndex);
        }
    }
}

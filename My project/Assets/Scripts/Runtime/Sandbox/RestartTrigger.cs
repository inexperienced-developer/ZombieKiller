using UnityEngine;
using UnityEngine.SceneManagement;

namespace RaceForTheCure.Sandbox
{
    /// <summary>
    /// Reloads the active scene when the configured key is pressed.
    /// Intended for dev/test use in the sandbox map.
    /// </summary>
    public class RestartTrigger : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Key to press to reload the current scene.")]
        private KeyCode _restartKey = KeyCode.F5;

        public KeyCode RestartKey => _restartKey;

        private void Update()
        {
            if (Input.GetKeyDown(_restartKey))
            {
                Restart();
            }
        }

        private void Restart()
        {
            Scene activeScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(activeScene.buildIndex);
        }
    }
}

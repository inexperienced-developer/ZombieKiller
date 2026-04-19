using UnityEngine;
using UnityEngine.InputSystem;

namespace RaceForTheCure.Input
{
    /// <summary>
    /// Shared input channel. Owns a single PlayerInputActions instance and persists
    /// binding overrides so rebinds made via a settings menu apply to every consumer.
    /// Any system that needs input should reference this SO, not instantiate its own
    /// PlayerInputActions.
    /// </summary>
    [CreateAssetMenu(fileName = "InputChannel", menuName = "RFTC/Input/Input Channel")]
    public class InputChannel : ScriptableObject
    {
        private const string bindings_prefs_key = "RFTC_InputBindingOverrides";
        private PlayerInputActions _actions;
        public PlayerInputActions.PlayerActions Player => EnsureInitialized().Player;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public PlayerInputActions.DeveloperActions Developer => EnsureInitialized().Developer;
#endif
        public InputActionAsset Asset => EnsureInitialized().asset;

        /// <summary>
        /// Persist current binding overrides to PlayerPrefs. Call from a settings menu after rebinding.
        /// </summary>
        public void SaveBindingOverrides()
        {
            if (_actions == null) return;
            string json = _actions.asset.SaveBindingOverridesAsJson();
            PlayerPrefs.SetString(bindings_prefs_key, json);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Remove all runtime binding overrides and return to the defaults baked into the actions asset.
        /// </summary>
        public void ResetBindings()
        {
            EnsureInitialized();
            _actions.asset.RemoveAllBindingOverrides();
            PlayerPrefs.DeleteKey(bindings_prefs_key);
        }

        private PlayerInputActions EnsureInitialized()
        {
            if (_actions == null)
            {
                _actions = new PlayerInputActions();
                LoadBindingOverrides();
                _actions.Enable();
            }
            return _actions;
        }

        private void LoadBindingOverrides()
        {
            string json = PlayerPrefs.GetString(bindings_prefs_key, string.Empty);
            if (!string.IsNullOrEmpty(json)) _actions.asset.LoadBindingOverridesFromJson(json);
        }

        private void OnDisable()
        {
            if (_actions != null)
            {
                _actions.Disable();
                if (Application.isPlaying) _actions.Dispose();
                _actions = null;
            }
        }

    }
}

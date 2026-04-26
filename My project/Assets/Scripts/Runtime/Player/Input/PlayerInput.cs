using RaceForTheCure.ScriptableObjects.Utilities;
using UnityEngine;

namespace RaceForTheCure.Input
{
    /// <summary>
    /// Per-player input accessor. Reads values from the shared InputChannel
    /// rather than instantiating its own PlayerInputActions, so rebindings
    /// from the settings menu propagate to every consumer.
    /// </summary>
    public class PlayerInput : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("Shared input channel asset. All input consumers should reference the same channel.")]
        private InputChannel _inputChannel;
        private InputChannel InputChannel
        {
            get
            {
                if (_inputChannel == null) _inputChannel = SOLoader.TryGetSO(SOConstants.INPUT_CHANNEL) as InputChannel;
                return _inputChannel;
            }
        }

        public virtual Vector2 Move => InputChannel.Player.Move.ReadValue<Vector2>();
        public virtual Vector2 Look => InputChannel.Player.Look.ReadValue<Vector2>();
        public virtual bool Jump => InputChannel.Player.Jump.triggered;
        public virtual bool Crouch => InputChannel.Player.Crouch.IsPressed();
        public virtual bool Walk => InputChannel.Player.Walk.IsPressed();
    }
}

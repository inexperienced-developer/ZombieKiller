using RaceForTheCure.Attributes;
using RaceForTheCure.Input;
using UnityEngine;

namespace RaceForTheCure.Player.Look
{
    /// <summary>
    /// First-person mouse look. Yaw on the player root, pitch on the camera child (clamped).
    /// Locks the cursor on Awake.
    /// </summary>
    [RequireComponent(typeof(PlayerInput))]
    public class SurvivorLook : MonoBehaviour
    {
        [SerializeField] private PlayerInput _input;
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private float _sensitivity = 0.1f;
        [SerializeField] private bool _lockCursor = true;

        [SerializeField, MinMaxSlider(-90f, 90f)]
        private Vector2 _pitchRange = new Vector2(-85f, 85f);

        private float _pitch;

        private void Awake()
        {
            if (_input == null) _input = GetComponent<PlayerInput>();
            if (_cameraTransform == null) _cameraTransform = GetComponentInChildren<Camera>().transform;
            if (_lockCursor)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void Update()
        {
            Vector2 look = _input.Look;
            transform.Rotate(Vector3.up, look.x * _sensitivity);
            _pitch = Mathf.Clamp(_pitch - look.y * _sensitivity, _pitchRange.x, _pitchRange.y);
            _cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }
    }
}

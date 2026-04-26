using RaceForTheCure.Input;
using UnityEngine;

namespace RaceForTheCure.Player.Locomotion
{
    /// <summary>
    /// CharacterController-based ground locomotion: run (default), walk (held), crouch (held).
    /// Owns accel/decel, gravity, crouch transition, and headroom-blocked stand-up.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInput))]
    public class SurvivorLocomotion : MonoBehaviour
    {
        private const float standing_height = 1.8f;
        private const float crouched_height = 0.9f;
        private const float standing_center_y = 0.9f;
        private const float crouched_center_y = 0.45f;
        private const float standing_camera_y = 1.65f;
        private const float crouched_camera_y = 0.75f;
        private const float gravity_mps2 = 9.81f;
        private const float headroom_check_padding = 0.05f;

        private static readonly Collider[] headroom_buffer = new Collider[4];

        [SerializeField] private PlayerInput _input;
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private float _walkSpeed = 2.4f;
        [SerializeField] private float _runSpeed = 6.0f;
        [SerializeField] private float _crouchSpeed = 1.5f;
        [SerializeField] private float _gravityMultiplier = 2.5f;
        [SerializeField] private float _crouchTransitionSeconds = 0.12f;
        [SerializeField] private float _accelSeconds = 0.1f;
        [SerializeField] private LayerMask _ceilingMask = 1 << 31;

        private CharacterController _controller;
        private Vector3 _horizontalVelocity;
        private float _verticalVelocity;
        private float _crouchT;
        private MovementState _state;

        public MovementState State => _state;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (_input == null) _input = GetComponent<PlayerInput>();
            if (_cameraTransform == null) _cameraTransform = GetComponentInChildren<Camera>().transform;
        }

        private void Update()
        {
            Vector2 moveInput = _input.Move;
            bool walkHeld = _input.Walk;
            bool crouchHeld = _input.Crouch;

            UpdateCrouch(crouchHeld);
            UpdateHorizontalVelocity(moveInput, walkHeld, crouchHeld);
            UpdateVerticalVelocity();
            ApplyMove();
            UpdateState(moveInput, walkHeld);
        }

        private void UpdateCrouch(bool crouchHeld)
        {
            float dir = crouchHeld ? 1f : (HasHeadroom() ? -1f : 0f);
            _crouchT = Mathf.Clamp01(_crouchT + dir * Time.deltaTime / _crouchTransitionSeconds);

            _controller.height = Mathf.Lerp(standing_height, crouched_height, _crouchT);
            Vector3 center = _controller.center;
            center.y = Mathf.Lerp(standing_center_y, crouched_center_y, _crouchT);
            _controller.center = center;

            if (_cameraTransform != null)
            {
                Vector3 localPos = _cameraTransform.localPosition;
                localPos.y = Mathf.Lerp(standing_camera_y, crouched_camera_y, _crouchT);
                _cameraTransform.localPosition = localPos;
            }
        }

        private bool HasHeadroom()
        {
            if (_crouchT <= 0.001f) return true;

            float centerWorldPosY = transform.position.y + standing_center_y;
            float endsphereOffset = standing_height * 0.5f - _controller.radius;
            Vector3 bottom = new Vector3(transform.position.x, centerWorldPosY - endsphereOffset, transform.position.z);
            Vector3 top = new Vector3(transform.position.x, centerWorldPosY + endsphereOffset, transform.position.z);
            int hits = Physics.OverlapCapsuleNonAlloc(bottom, top, _controller.radius + headroom_check_padding, headroom_buffer, _ceilingMask, QueryTriggerInteraction.Ignore);
            return hits == 0;
        }

        private void UpdateHorizontalVelocity(Vector2 moveInput, bool walkHeld, bool crouchHeld)
        {
            float targetSpeed;
            bool crouched = _crouchT >= 1f;
            if (crouchHeld || crouched) targetSpeed = _crouchSpeed;
            else if (walkHeld) targetSpeed = _walkSpeed;
            else targetSpeed = _runSpeed;

            Vector2 clamped = moveInput.sqrMagnitude > 1f ? moveInput.normalized : moveInput;
            Vector3 worldDir = transform.TransformDirection(new Vector3(clamped.x, 0f, clamped.y));
            Vector3 desired = clamped.sqrMagnitude < 0.0001f ? Vector3.zero : worldDir * targetSpeed;

            float maxDelta = _runSpeed / _accelSeconds * Time.deltaTime;
            _horizontalVelocity = Vector3.MoveTowards(_horizontalVelocity, desired, maxDelta);
        }

        private void UpdateVerticalVelocity()
        {
            if (_controller.isGrounded && _verticalVelocity < 0f) _verticalVelocity = -2f;
            else _verticalVelocity -= gravity_mps2 * _gravityMultiplier * Time.deltaTime;
        }

        private void ApplyMove()
        {
            Vector3 motion = _horizontalVelocity + Vector3.up * _verticalVelocity;
            _controller.Move(motion * Time.deltaTime);
        }

        private void UpdateState(Vector2 moveInput, bool walkHeld)
        {
            bool moving = moveInput.sqrMagnitude > 0.0001f && _horizontalVelocity.sqrMagnitude > 0.0001f;
            bool crouched = _crouchT > 0.5f;

            _state = (crouched, moving, walkHeld) switch
            {
                (true,  true,  _    ) => MovementState.CrouchMoving,
                (true,  false, _    ) => MovementState.Crouching,
                (false, true,  true ) => MovementState.Walking,
                (false, true,  false) => MovementState.Running,
                _                     => MovementState.Idle,
            };
        }
    }
}

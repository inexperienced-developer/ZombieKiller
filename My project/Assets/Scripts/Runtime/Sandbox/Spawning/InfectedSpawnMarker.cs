using UnityEngine;

namespace RaceForTheCure.Sandbox.Spawning
{
    /// <summary>
    /// Scene-placed marker for an infected spawn. Kind is serialized, gizmo color is resolved
    /// from an optional <see cref="InfectedKindPalette"/> so every kind reads as a distinct color
    /// in Scene view.
    /// </summary>
    public class InfectedSpawnMarker : MonoBehaviour
    {
        private const float gizmo_radius = 0.5f;
        private const float gizmo_arrow_length = 1.0f;

        [SerializeField]
        [Tooltip("Which infected archetype will spawn at this location.")]
        private InfectedKind _kind = InfectedKind.Common;

        [SerializeField]
        [Tooltip("Optional. If null, uses Color.magenta as a missing-palette warning color in gizmos.")]
        private InfectedKindPalette _palette;

        public InfectedKind Kind => _kind;
        public Vector3 Position => transform.position;
        public Quaternion Rotation => transform.rotation;

        private void OnDrawGizmos() => DrawInfectedGizmo();

        private void DrawInfectedGizmo()
        {
            Gizmos.color = _palette != null ? _palette.ColorFor(_kind) : Color.magenta;
            Gizmos.DrawWireSphere(transform.position, gizmo_radius);

            Vector3 arrowEnd = transform.position + transform.forward * gizmo_arrow_length;
            Gizmos.DrawLine(transform.position, arrowEnd);

            Vector3 right = transform.right * 0.2f;
            Vector3 back = -transform.forward * 0.3f;
            Gizmos.DrawLine(arrowEnd, arrowEnd + back + right);
            Gizmos.DrawLine(arrowEnd, arrowEnd + back - right);
        }
    }
}

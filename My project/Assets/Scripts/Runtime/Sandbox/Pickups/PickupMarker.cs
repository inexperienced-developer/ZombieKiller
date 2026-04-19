using UnityEngine;

namespace RaceForTheCure.Sandbox.Pickups
{
    /// <summary>
    /// Scene-placed marker that says "spawn one instance of this PickupDefinition's prefab here".
    /// Purely data: the PickupSpawner reads markers on Start and re-reads them on Respawn.
    /// </summary>
    public class PickupMarker : MonoBehaviour
    {
        private const float gizmo_radius = 0.35f;
        private const float label_offset = 0.6f;

        [SerializeField]
        [Tooltip("Pickup definition to spawn at this marker's transform. Leave null to disable this marker.")]
        private PickupDefinition _definition;

        public Vector3 Position => transform.position;
        public Quaternion Rotation => transform.rotation;
        public PickupDefinition Definition => _definition;

        private void OnDrawGizmos() => DrawPickupGizmo();

        private void DrawPickupGizmo()
        {
            Color color = _definition != null ? _definition.GizmoColor : Color.gray;
            Gizmos.color = color;
            Gizmos.DrawWireSphere(transform.position, gizmo_radius);

            // Small vertical tick so pickup markers read differently from spawn-marker wire spheres.
            Vector3 top = transform.position + Vector3.up * label_offset;
            Gizmos.DrawLine(transform.position, top);
            Gizmos.DrawWireCube(top, Vector3.one * 0.1f);
        }
    }
}

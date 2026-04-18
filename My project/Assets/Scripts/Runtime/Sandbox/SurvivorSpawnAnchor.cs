using UnityEngine;

namespace RaceForTheCure.Sandbox
{
    /// <summary>
    /// Marks the survivor spawn position in a scene.
    /// Place one instance in the scene at the desired spawn location.
    /// </summary>
    public class SurvivorSpawnAnchor : MonoBehaviour
    {
        private const float _GIZMO_RADIUS = 0.5f;
        private const float _GIZMO_ARROW_LENGTH = 1.5f;

        private static readonly Color _gizmoColor = new Color(0.18f, 0.78f, 0.24f, 0.8f);

        public Vector3 SpawnPosition => transform.position;
        public Quaternion SpawnRotation => transform.rotation;

        private void OnDrawGizmos()
        {
            DrawSpawnGizmo();
        }

        private void DrawSpawnGizmo()
        {
            Gizmos.color = _gizmoColor;
            Gizmos.DrawWireSphere(transform.position, _GIZMO_RADIUS);

            Vector3 arrowEnd = transform.position + transform.forward * _GIZMO_ARROW_LENGTH;
            Gizmos.DrawLine(transform.position, arrowEnd);

            Vector3 right = transform.right * 0.3f;
            Vector3 back = -transform.forward * 0.4f;
            Gizmos.DrawLine(arrowEnd, arrowEnd + back + right);
            Gizmos.DrawLine(arrowEnd, arrowEnd + back - right);
        }
    }
}

using UnityEngine;

namespace RaceForTheCure.Sandbox
{
    /// <summary>
    /// Marks a survivor spawn position. Multiple instances per scene are allowed.
    /// </summary>
    public class SurvivorSpawnAnchor : MonoBehaviour
    {
        [SerializeField] private float _gizmoRadius = 0.5f;
        [SerializeField] private float _gizmoArrowLength = 1.5f;
        [SerializeField] private Color _gizmoColor;

        public Vector3 SpawnPosition => transform.position;
        public Quaternion SpawnRotation => transform.rotation;

        private void OnDrawGizmos() => DrawSpawnGizmo();

        private void DrawSpawnGizmo()
        {
            Gizmos.color = _gizmoColor;
            Gizmos.DrawWireSphere(transform.position, _gizmoRadius);

            Vector3 arrowEnd = transform.position + transform.forward * _gizmoArrowLength;
            Gizmos.DrawLine(transform.position, arrowEnd);

            Vector3 right = transform.right * 0.3f;
            Vector3 back = -transform.forward * 0.4f;
            Gizmos.DrawLine(arrowEnd, arrowEnd + back + right);
            Gizmos.DrawLine(arrowEnd, arrowEnd + back - right);
        }
    }
}

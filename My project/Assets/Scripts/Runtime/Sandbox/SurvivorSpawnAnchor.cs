using UnityEngine;

namespace RaceForTheCure.Sandbox
{
    /// <summary>
    /// Marks the survivor spawn position in a scene.
    /// Place one instance in the scene at the desired spawn location.
    /// </summary>
    public class SurvivorSpawnAnchor : MonoBehaviour
    {
        [SerializeField] private float _gizmoRadius = 0.5f;
        [SerializeField] private float _gizmoArrowLength = 1.5f;
        [SerializeField] private string _gizmoColorHex = "#350a69";

        private Color _gizmoColor
        {
            get
            {
                ColorUtility.TryParseHtmlString($"{_gizmoColorHex}", out Color c);
                c.a = 0.8f;
                return c;
            }
        }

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

using UnityEngine;

namespace RaceForTheCure.Sandbox.Pickups
{
    /// <summary>
    /// Data-driven description of a single pickup type. The prefab slot holds the placeholder
    /// primitive; later iterations will swap in real art without touching markers or the controller.
    /// </summary>
    [CreateAssetMenu(fileName = "PickupDefinition", menuName = "RFTC/Sandbox/Pickup Definition")]
    public class PickupDefinition : ScriptableObject
    {
        [SerializeField]
        [Tooltip("Human-readable label shown in the inspector and editor tooling.")]
        private string _displayName = "Unnamed Pickup";

        [SerializeField]
        [Tooltip("Prefab instantiated at each PickupMarker referencing this definition.")]
        private GameObject _prefab;

        [SerializeField]
        [Tooltip("Color used for PickupMarker gizmos referencing this definition.")]
        private Color _gizmoColor = Color.white;

        [SerializeField]
        [Tooltip("Category of pickup (weapon / ammo / heal item).")]
        private PickupKind _kind = PickupKind.Weapon;

        public string DisplayName => _displayName;
        public GameObject Prefab => _prefab;
        public Color GizmoColor => _gizmoColor;
        public PickupKind Kind => _kind;
    }
}

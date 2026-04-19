using UnityEngine;

namespace RaceForTheCure.Sandbox.Spawning
{
    /// <summary>
    /// Per-kind gizmo color lookup for InfectedSpawnMarker. One serialized field per InfectedKind
    /// so colors are tunable in the inspector without touching code.
    /// </summary>
    [CreateAssetMenu(fileName = "InfectedKindPalette", menuName = "RFTC/Sandbox/Infected Kind Palette")]
    public class InfectedKindPalette : ScriptableObject
    {
        [SerializeField] private Color _common = new Color(0.55f, 0.55f, 0.55f, 1f);
        [SerializeField] private Color _dummy = new Color(1.00f, 1.00f, 1.00f, 1f);
        [SerializeField] private Color _puker = new Color(0.30f, 0.80f, 0.10f, 1f);
        [SerializeField] private Color _strangler = new Color(0.65f, 0.25f, 0.95f, 1f);
        [SerializeField] private Color _pouncer = new Color(0.95f, 0.55f, 0.10f, 1f);
        [SerializeField] private Color _bulldozer = new Color(0.85f, 0.15f, 0.15f, 1f);
        [SerializeField] private Color _acidic = new Color(0.85f, 0.85f, 0.10f, 1f);
        [SerializeField] private Color _rider = new Color(0.10f, 0.55f, 0.90f, 1f);
        [SerializeField] private Color _wailer = new Color(0.95f, 0.45f, 0.75f, 1f);
        [SerializeField] private Color _juggernaut = new Color(0.35f, 0.20f, 0.05f, 1f);

        public Color ColorFor(InfectedKind kind)
        {
            return kind switch
            {
                InfectedKind.Common => _common,
                InfectedKind.Dummy => _dummy,
                InfectedKind.Puker => _puker,
                InfectedKind.Strangler => _strangler,
                InfectedKind.Pouncer => _pouncer,
                InfectedKind.Bulldozer => _bulldozer,
                InfectedKind.Acidic => _acidic,
                InfectedKind.Rider => _rider,
                InfectedKind.Wailer => _wailer,
                InfectedKind.Juggernaut => _juggernaut,
                _ => Color.magenta,
            };
        }
    }
}

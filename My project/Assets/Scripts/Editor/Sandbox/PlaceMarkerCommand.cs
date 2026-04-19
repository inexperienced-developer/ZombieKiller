using UnityEditor;
using UnityEngine;
using RaceForTheCure.Sandbox;
using RaceForTheCure.Sandbox.Pickups;
using RaceForTheCure.Sandbox.Spawning;

namespace RaceForTheCure.Editor.Sandbox
{
    /// <summary>Creates a sandbox marker GameObject for a palette entry and registers it with Undo.</summary>
    public static class PlaceMarkerCommand
    {
        public static GameObject Execute(PaletteEntry entry, Vector3 worldPosition)
        {
            GameObject go = entry.Kind switch
            {
                PaletteEntryKind.Pickup => CreatePickup(entry.PickupDefinition),
                PaletteEntryKind.Infected => CreateInfected(entry.InfectedKind),
                PaletteEntryKind.Survivor => CreateSurvivor(),
                _ => null,
            };

            if (go == null) return null;

            go.transform.position = worldPosition;
            Undo.RegisterCreatedObjectUndo(go, "Place Sandbox Marker");
            return go;
        }

        private static GameObject CreatePickup(PickupDefinition definition)
        {
            string suffix = definition != null ? definition.name : "None";
            GameObject go = new GameObject($"PickupMarker_{suffix}");
            PickupMarker marker = go.AddComponent<PickupMarker>();

            if (definition != null)
            {
                SerializedObject so = new SerializedObject(marker);
                so.FindProperty("_definition").objectReferenceValue = definition;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            return go;
        }

        private static GameObject CreateInfected(InfectedKind kind)
        {
            GameObject go = new GameObject($"InfectedSpawnMarker_{kind}");
            InfectedSpawnMarker marker = go.AddComponent<InfectedSpawnMarker>();

            SerializedObject so = new SerializedObject(marker);
            so.FindProperty("_kind").enumValueIndex = (int)kind;
            so.ApplyModifiedPropertiesWithoutUndo();

            return go;
        }

        private static GameObject CreateSurvivor()
        {
            GameObject go = new GameObject("SurvivorSpawnAnchor");
            go.AddComponent<SurvivorSpawnAnchor>();
            return go;
        }
    }
}

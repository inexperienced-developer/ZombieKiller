using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using RaceForTheCure.Sandbox;
using RaceForTheCure.Sandbox.Pickups;
using RaceForTheCure.Sandbox.Spawning;

namespace RaceForTheCure.Editor.Sandbox
{
    /// <summary>Editor window that places sandbox markers via a top-down map canvas.</summary>
    public class SandboxPlacementEditorWindow : EditorWindow
    {
        private const float default_map_size = 50f;
        private const float left_panel_width = 180f;
        private const float render_height_above_plane = 100f;
        private const int render_texture_size = 512;
        private const float overlay_dot_size = 8f;

        private static readonly Color survivor_overlay_color = new Color(0.2f, 0.9f, 1f, 1f);
        private static readonly Color missing_definition_color = new Color(0.6f, 0.6f, 0.6f, 1f);
        private static readonly Color missing_palette_color = Color.magenta;

        private readonly List<PaletteEntry> _palette = new List<PaletteEntry>();
        private readonly PaletteState _state = new PaletteState();

        private Vector2 _worldMin = new Vector2(-default_map_size * 0.5f, -default_map_size * 0.5f);
        private Vector2 _worldMax = new Vector2(default_map_size * 0.5f, default_map_size * 0.5f);
        private float _worldY = 0f;
        private Vector2 _paletteScroll;
        private RenderTexture _mapTexture;
        private InfectedKindPalette _cachedPalette;

        [MenuItem("Window/RFTC/Sandbox Placement")]
        public static void Open() => GetWindow<SandboxPlacementEditorWindow>("Sandbox Placement");

        private void OnEnable()
        {
            BuildPalette();
            RenderMap();
            EditorApplication.hierarchyChanged += Repaint;
        }

        private void OnDisable()
        {
            EditorApplication.hierarchyChanged -= Repaint;
            ReleaseMapTexture();
        }

        private void OnInspectorUpdate() => Repaint();

        private void OnGUI()
        {
            DrawToolbar();
            EditorGUILayout.BeginHorizontal();
            DrawPalette();
            DrawMapArea();
            EditorGUILayout.EndHorizontal();
        }

        private void DrawToolbar()
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Button("Refresh", EditorStyles.toolbarButton, GUILayout.Width(80)))
            {
                BuildPalette();
                RenderMap();
            }
            GUILayout.Space(12);
            GUILayout.Label("Min", GUILayout.Width(26));
            _worldMin = EditorGUILayout.Vector2Field(GUIContent.none, _worldMin, GUILayout.Width(140));
            GUILayout.Label("Max", GUILayout.Width(28));
            _worldMax = EditorGUILayout.Vector2Field(GUIContent.none, _worldMax, GUILayout.Width(140));
            GUILayout.Label("Y", GUILayout.Width(14));
            _worldY = EditorGUILayout.FloatField(_worldY, GUILayout.Width(50));
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();
        }

        private void DrawPalette()
        {
            EditorGUILayout.BeginVertical(GUILayout.Width(left_panel_width));
            _paletteScroll = EditorGUILayout.BeginScrollView(_paletteScroll);
            for (int i = 0; i < _palette.Count; i++)
            {
                PaletteEntry entry = _palette[i];
                bool isArmed = _state.IsArmed && IsSameEntry(_state.ArmedEntry.Value, entry);
                GUIStyle style = isArmed ? GetArmedButtonStyle() : GUI.skin.button;
                if (GUILayout.Button(entry.DisplayName, style))
                {
                    _state.Arm(entry);
                }
            }
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        private void DrawMapArea()
        {
            Rect canvasRect = GUILayoutUtility.GetRect(0, 0, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

            if (_mapTexture != null)
            {
                EditorGUI.DrawPreviewTexture(canvasRect, _mapTexture);
            }
            else
            {
                EditorGUI.DrawRect(canvasRect, new Color(0.18f, 0.18f, 0.18f));
                EditorGUI.LabelField(canvasRect, "(no map render)", EditorStyles.centeredGreyMiniLabel);
            }

            MapCoordinateTransform transform = new MapCoordinateTransform(canvasRect, _worldMin, _worldMax, _worldY);
            DrawMarkerOverlay(canvasRect, transform);

            HandleCanvasClick(canvasRect, transform);
        }

        private void DrawMarkerOverlay(Rect canvasRect, MapCoordinateTransform transform)
        {
            foreach (PickupMarker m in FindObjectsByType<PickupMarker>(FindObjectsInactive.Include))
            {
                Color color = m.Definition != null ? m.Definition.GizmoColor : missing_definition_color;
                DrawOverlayDot(canvasRect, transform, m.Position, color);
            }
            foreach (InfectedSpawnMarker m in FindObjectsByType<InfectedSpawnMarker>(FindObjectsInactive.Include))
            {
                Color color = _cachedPalette != null ? _cachedPalette.ColorFor(m.Kind) : missing_palette_color;
                DrawOverlayDot(canvasRect, transform, m.Position, color);
            }
            foreach (SurvivorSpawnAnchor a in FindObjectsByType<SurvivorSpawnAnchor>(FindObjectsInactive.Include))
            {
                DrawOverlayDot(canvasRect, transform, a.SpawnPosition, survivor_overlay_color);
            }
        }

        private static void DrawOverlayDot(Rect canvasRect, MapCoordinateTransform transform, Vector3 worldPos, Color color)
        {
            Vector2 screen = transform.WorldToScreen(worldPos);
            if (!canvasRect.Contains(screen)) return;
            Rect dotRect = new Rect(screen.x - overlay_dot_size * 0.5f, screen.y - overlay_dot_size * 0.5f, overlay_dot_size, overlay_dot_size);
            EditorGUI.DrawRect(dotRect, color);
        }

        private void HandleCanvasClick(Rect canvasRect, MapCoordinateTransform transform)
        {
            Event evt = Event.current;
            if (evt.type != EventType.MouseDown || evt.button != 0) return;
            if (!canvasRect.Contains(evt.mousePosition)) return;
            if (!_state.IsArmed) return;

            Vector3 worldPos = transform.ScreenToWorld(evt.mousePosition);

            PlaceMarkerCommand.Execute(_state.ArmedEntry.Value, worldPos);
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            evt.Use();
        }

        private void BuildPalette()
        {
            _palette.Clear();

            string[] guids = AssetDatabase.FindAssets("t:PickupDefinition");
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                PickupDefinition def = AssetDatabase.LoadAssetAtPath<PickupDefinition>(path);
                if (def == null) continue;
                _palette.Add(new PaletteEntry
                {
                    Kind = PaletteEntryKind.Pickup,
                    PickupDefinition = def,
                    DisplayName = $"Pickup: {def.DisplayName}",
                });
            }

            foreach (InfectedKind kind in Enum.GetValues(typeof(InfectedKind)))
            {
                _palette.Add(new PaletteEntry
                {
                    Kind = PaletteEntryKind.Infected,
                    InfectedKind = kind,
                    DisplayName = $"Infected: {kind}",
                });
            }

            _palette.Add(new PaletteEntry
            {
                Kind = PaletteEntryKind.Survivor,
                DisplayName = "Survivor Spawn",
            });

            string[] paletteGuids = AssetDatabase.FindAssets("t:InfectedKindPalette");
            _cachedPalette = paletteGuids.Length > 0
                ? AssetDatabase.LoadAssetAtPath<InfectedKindPalette>(AssetDatabase.GUIDToAssetPath(paletteGuids[0]))
                : null;
        }

        private void RenderMap()
        {
            ReleaseMapTexture();

            GameObject cameraHost = new GameObject("SandboxPlacement_TempCamera");
            cameraHost.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                Camera camera = cameraHost.AddComponent<Camera>();
                camera.orthographic = true;
                Vector2 size = _worldMax - _worldMin;
                camera.orthographicSize = Mathf.Max(size.x, size.y) * 0.5f;
                Vector2 center = (_worldMin + _worldMax) * 0.5f;
                cameraHost.transform.position = new Vector3(center.x, _worldY + render_height_above_plane, center.y);
                cameraHost.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(0.12f, 0.12f, 0.12f);

                RenderTexture rt = new RenderTexture(render_texture_size, render_texture_size, 16);
                camera.targetTexture = rt;
                camera.Render();
                camera.targetTexture = null;

                _mapTexture = rt;
            }
            finally
            {
                DestroyImmediate(cameraHost);
            }
        }

        private void ReleaseMapTexture()
        {
            if (_mapTexture == null) return;
            _mapTexture.Release();
            DestroyImmediate(_mapTexture);
            _mapTexture = null;
        }

        private static bool IsSameEntry(PaletteEntry a, PaletteEntry b)
        {
            if (a.Kind != b.Kind) return false;
            return a.Kind switch
            {
                PaletteEntryKind.Pickup => a.PickupDefinition == b.PickupDefinition,
                PaletteEntryKind.Infected => a.InfectedKind == b.InfectedKind,
                PaletteEntryKind.Survivor => true,
                _ => false,
            };
        }

        private static GUIStyle GetArmedButtonStyle()
        {
            GUIStyle style = new GUIStyle(GUI.skin.button);
            style.normal.textColor = Color.yellow;
            style.fontStyle = FontStyle.Bold;
            return style;
        }
    }
}

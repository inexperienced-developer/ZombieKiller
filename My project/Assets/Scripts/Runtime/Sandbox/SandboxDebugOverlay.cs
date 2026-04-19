#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using UnityEngine;
using RaceForTheCure.Input;
using RaceForTheCure.ScriptableObjects.Sandbox;
using RaceForTheCure.ScriptableObjects.Utilities;
using RaceForTheCure.Sandbox.Spawning;

namespace RaceForTheCure.Sandbox
{
    /// <summary>Debug-build-only IMGUI overlay that fires sandbox debug events via SandboxDebugChannel.</summary>
    public class SandboxDebugOverlay : MonoBehaviour
    {
        private const float overlay_width = 260f;
        private const float overlay_margin = 10f;
        private const int default_horde_size = 25;

        [SerializeField] private InputChannel _inputChannel;
        private InputChannel InputChannel
        {
            get
            {
                if (_inputChannel == null) _inputChannel = SOLoader.TryGetSO(SOConstants.INPUT_CHANNEL) as InputChannel;
                return _inputChannel;
            }
        }

        [SerializeField] private SandboxDebugChannel _debugChannel;
        private SandboxDebugChannel DebugChannel
        {
            get
            {
                if (_debugChannel == null) _debugChannel = SOLoader.TryGetSO(SOConstants.SANDBOX_DEBUG_CHANNEL) as SandboxDebugChannel;
                return _debugChannel;
            }
        }

        private int _hordeSize = default_horde_size;
        private string _hordeSizeText = default_horde_size.ToString();
        private bool _visible;
        private bool _enabled = true;

        private void OnEnable()
        {
            if (InputChannel == null)
            {
                Debug.LogError("SandboxDebugOverlay couldn't find InputChannel SO.");
                _enabled = false;
            }
            if (DebugChannel == null)
            {
                Debug.LogError("SandboxDebugOverlay couldn't find SandboxDebugChannel SO.");
                _enabled = false;
            }
        }

        private void Update()
        {
            if (!_enabled) return;
            if (InputChannel.Developer.ToggleSandboxDebug.triggered) _visible = !_visible;
        }

        private void OnGUI()
        {
            if (!_enabled || !_visible) return;
            Rect rect = new Rect(overlay_margin, overlay_margin, overlay_width, 0);
            GUILayout.BeginArea(rect, "Sandbox Debug", GUI.skin.window);
            DrawHordeSection();
            DrawSpecialsSection();
            DrawCrescendoSection();
            GUILayout.EndArea();
        }

        private void DrawHordeSection()
        {
            GUILayout.Label("Horde");
            GUILayout.BeginHorizontal();
            _hordeSizeText = GUILayout.TextField(_hordeSizeText, GUILayout.Width(60));
            if (int.TryParse(_hordeSizeText, out int parsed)) _hordeSize = parsed;
            if (GUILayout.Button("Spawn Horde")) RequestHorde();
            GUILayout.EndHorizontal();
        }

        private void DrawSpecialsSection()
        {
            GUILayout.Space(6);
            GUILayout.Label("Specials");
            foreach (InfectedKind kind in Enum.GetValues(typeof(InfectedKind)))
            {
                if (GUILayout.Button(kind.ToString())) RequestSpecial(kind);
            }
        }

        private void DrawCrescendoSection()
        {
            GUILayout.Space(6);
            GUILayout.Label("Crescendo");
            if (GUILayout.Button("Start Crescendo")) RequestCrescendoStart();
            if (GUILayout.Button("End Crescendo")) RequestCrescendoEnd();
        }

        private void RequestHorde() => DebugChannel.RaiseHorde(_hordeSize);
        private void RequestSpecial(InfectedKind kind) => DebugChannel.RaiseSpecial(kind);
        private void RequestCrescendoStart() => DebugChannel.RaiseCrescendoStart();
        private void RequestCrescendoEnd() => DebugChannel.RaiseCrescendoEnd();
    }
}
#endif

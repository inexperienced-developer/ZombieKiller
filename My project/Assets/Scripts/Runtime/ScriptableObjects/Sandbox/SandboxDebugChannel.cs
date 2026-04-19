using System;
using UnityEngine;
using RaceForTheCure.Sandbox.Spawning;

namespace RaceForTheCure.ScriptableObjects.Sandbox
{
    /// <summary>Fire-and-forget debug events for sandbox horde / special / crescendo triggers.</summary>
    [CreateAssetMenu(fileName = "SandboxDebugChannel", menuName = "RFTC/Sandbox/Debug Channel")]
    public class SandboxDebugChannel : ScriptableObject
    {
        private const string log_prefix = "[SandboxDebug";

        public event Action<int> OnHordeRequested;
        public event Action<InfectedKind> OnSpecialRequested;
        public event Action OnCrescendoStart;
        public event Action OnCrescendoEnd;

        public void RaiseHorde(int size)
        {
            Log($"Horde requested (size={size})");
            OnHordeRequested?.Invoke(size);
        }

        public void RaiseSpecial(InfectedKind kind)
        {
            Log($"Special requested: {kind}");
            OnSpecialRequested?.Invoke(kind);
        }

        public void RaiseCrescendoStart()
        {
            Log("Crescendo start");
            OnCrescendoStart?.Invoke();
        }

        public void RaiseCrescendoEnd()
        {
            Log("Crescendo end");
            OnCrescendoEnd?.Invoke();
        }

        private static void Log(string msg) => Debug.Log($"{log_prefix} {Time.time:F2}] {msg}");
    }
}

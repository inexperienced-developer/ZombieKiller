using System.Collections.Generic;
using UnityEngine;

namespace RaceForTheCure.ScriptableObjects.Utilities
{
    public static class SOLoader
    {
        public static Dictionary<string, ScriptableObject> SOCache = new();
        public static ScriptableObject TryGetSO(string name)
        {
            if (SOCache.TryGetValue(name, out ScriptableObject so)) return so;
            so = Resources.Load<ScriptableObject>(name);
            if (so != null)
            {
                SOCache[name] = so;
                return so;
            }
            Debug.LogError($"SO with name {name} not found in Resources.");
            return null;
        }
    }
}


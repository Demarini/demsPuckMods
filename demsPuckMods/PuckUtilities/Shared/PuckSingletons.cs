using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace PuckShared
{
    /// <summary>
    /// Since B1494 <c>MonoBehaviourSingleton&lt;T&gt;</c> and <c>NetworkBehaviourSingleton&lt;T&gt;</c>
    /// no longer expose a public <c>Instance</c>; the instance lives in a private static field.
    /// This reads that field (falling back to a scene search) so mods can reach ChatManager,
    /// ServerManager, GameModeManager, UIManager, ... again.
    ///
    /// Shared source: linked into each mod's csproj from PuckUtilities\Shared, not a separate DLL,
    /// because the loader takes the first *.dll it finds in the version folder.
    /// </summary>
    internal static class PuckSingletons
    {
        private static readonly Dictionary<Type, FieldInfo> FieldCache = new Dictionary<Type, FieldInfo>();

        /// <summary>Returns the singleton instance of <typeparamref name="T"/> or null.</summary>
        public static T Get<T>() where T : MonoBehaviour
        {
            FieldInfo field = GetInstanceField(typeof(T));
            if (field != null)
            {
                var value = field.GetValue(null) as T;
                if (value != null) return value;
            }

            // Not yet assigned (Awake not run) or singleton base changed again: fall back to a scene search.
            try { return UnityEngine.Object.FindAnyObjectByType<T>(); }
            catch { return null; }
        }

        private static FieldInfo GetInstanceField(Type type)
        {
            lock (FieldCache)
            {
                if (FieldCache.TryGetValue(type, out var cached)) return cached;
            }

            FieldInfo found = null;
            for (Type t = type; t != null && t != typeof(object); t = t.BaseType)
            {
                if (!t.IsGenericType) continue;
                Type def = t.GetGenericTypeDefinition();
                if (def != typeof(MonoBehaviourSingleton<>) && def != typeof(NetworkBehaviourSingleton<>)) continue;
                found = t.GetField("instance", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
                break;
            }

            lock (FieldCache) { FieldCache[type] = found; }
            return found;
        }
    }
}

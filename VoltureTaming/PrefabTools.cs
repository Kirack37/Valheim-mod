using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace VoltureTaming
{
    /// <summary>Helpers to set up a creature's components by borrowing the settings of another creature.</summary>
    internal static class PrefabTools
    {
        private const BindingFlags InstanceFields =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        /// <summary>Copies every field of <paramref name="from"/> into <paramref name="to"/>, except the skipped ones.</summary>
        public static void CopyFields<T>(T from, T to, Func<FieldInfo, bool> skip = null)
        {
            foreach (FieldInfo field in typeof(T).GetFields(InstanceFields))
            {
                if (skip == null || !skip(field))
                {
                    field.SetValue(to, field.GetValue(from));
                }
            }
        }

        /// <summary>
        /// For every field of type <paramref name="fieldType"/>: a reference to <paramref name="oldValue"/> becomes
        /// <paramref name="newValue"/>, and any other reference is cleared.
        /// </summary>
        public static void ReplaceReferences(object target, Type fieldType, object oldValue, object newValue)
        {
            foreach (FieldInfo field in target.GetType().GetFields(InstanceFields).Where(f => f.FieldType == fieldType))
            {
                object value = field.GetValue(target);
                field.SetValue(target, value != null && value.Equals(oldValue) ? newValue : null);
            }
        }

        /// <summary>
        /// Finds a prefab by name, ignoring case if there is no exact match. Logs a warning if there is none.
        /// </summary>
        public static UnityEngine.GameObject FindPrefab(ZNetScene scene, string name)
        {
            UnityEngine.GameObject prefab = scene.GetPrefab(name) ??
                scene.m_prefabs.FirstOrDefault(p => p != null && string.Equals(p.name, name, StringComparison.OrdinalIgnoreCase));
            if (prefab == null)
            {
                VoltureTamingPlugin.Log.LogWarning($"Prefab '{name}' not found; check the names in the config.");
            }

            return prefab;
        }

        /// <summary>Parses a comma-separated list of prefab names from the config.</summary>
        public static List<string> ParseNames(string names)
        {
            return names.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(name => name.Trim())
                .Where(name => name.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        /// <summary>Name of the prefab an object was spawned from ("VoltureEgg(Clone)" -> "VoltureEgg").</summary>
        public static string PrefabName(string objectName)
        {
            int clone = objectName.IndexOf("(Clone)", StringComparison.Ordinal);
            return (clone >= 0 ? objectName.Substring(0, clone) : objectName).Trim();
        }
    }
}

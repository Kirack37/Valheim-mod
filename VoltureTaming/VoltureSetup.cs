using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace VoltureTaming
{
    /// <summary>
    /// When a world loads, makes the volture tameable (borrowing the wolf's taming setup) and lets tamed voltures
    /// lay eggs (borrowing the hen's breeding setup).
    /// </summary>
    [HarmonyPatch(typeof(ZNetScene), "Awake")]
    internal static class VoltureSetup
    {
        private const string TamingTemplate = "Wolf";
        private const string BreedingTemplate = "Hen";

        [HarmonyPostfix]
        private static void Postfix(ZNetScene __instance)
        {
            GameObject volture = FindPrefab(__instance, VoltureTamingPlugin.CreaturePrefab.Value);
            if (volture == null)
            {
                return;
            }

            if (VoltureTamingPlugin.TamingEnabled.Value)
            {
                MakeTameable(__instance, volture);
            }

            if (VoltureTamingPlugin.LayEggs.Value)
            {
                MakeEggLayer(__instance, volture);
            }
        }

        private static void MakeTameable(ZNetScene scene, GameObject volture)
        {
            MonsterAI ai = volture.GetComponent<MonsterAI>();
            GameObject template = FindPrefab(scene, TamingTemplate);
            Tameable wolfTaming = template != null ? template.GetComponent<Tameable>() : null;
            if (ai == null || wolfTaming == null)
            {
                VoltureTamingPlugin.Log.LogWarning("Could not make voltures tameable: the volture or the wolf changed.");
                return;
            }

            Tameable tameable = volture.GetComponent<Tameable>();
            if (tameable == null)
            {
                tameable = volture.AddComponent<Tameable>();
                // Saddles belong to rideable creatures only.
                PrefabTools.CopyFields(wolfTaming, tameable, field => field.Name.ToLowerInvariant().Contains("addle"));
            }

            tameable.m_tamingTime = VoltureTamingPlugin.TamingTime.Value;
            tameable.m_commandable = VoltureTamingPlugin.Commandable.Value;

            var food = new List<ItemDrop>();
            var unknown = new List<string>();
            foreach (string name in PrefabTools.ParseNames(VoltureTamingPlugin.TamingFood.Value))
            {
                GameObject prefab = scene.GetPrefab(name);
                ItemDrop item = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
                if (item != null)
                {
                    food.Add(item);
                }
                else
                {
                    unknown.Add(name);
                }
            }

            if (unknown.Count > 0)
            {
                VoltureTamingPlugin.Log.LogInfo($"Ignored unknown volture food: {string.Join(", ", unknown)}");
            }

            ai.m_consumeItems = food;

            // Voltures fly, so they look for food further away and may eat it from a little higher up than a wolf.
            MonsterAI wolfAI = template.GetComponent<MonsterAI>();
            if (wolfAI != null)
            {
                ai.m_consumeSearchInterval = wolfAI.m_consumeSearchInterval;
                ai.m_consumeSearchRange = Mathf.Max(wolfAI.m_consumeSearchRange, 15f);
                ai.m_consumeRange = Mathf.Max(wolfAI.m_consumeRange, 3f);
            }
        }

        private static void MakeEggLayer(ZNetScene scene, GameObject volture)
        {
            if (volture.GetComponent<Procreation>() != null)
            {
                return;
            }

            if (volture.GetComponent<Tameable>() == null)
            {
                VoltureTamingPlugin.Log.LogWarning("Voltures only lay eggs when they can be tamed; enable [Taming] Enabled.");
                return;
            }

            GameObject egg = FindPrefab(scene, VoltureTamingPlugin.EggPrefab.Value);
            GameObject template = FindPrefab(scene, BreedingTemplate);
            Procreation henBreeding = template != null ? template.GetComponent<Procreation>() : null;
            if (egg == null || henBreeding == null)
            {
                return;
            }

            Procreation breeding = volture.AddComponent<Procreation>();
            PrefabTools.CopyFields(henBreeding, breeding);
            // The hen's references point at chickens: its eggs become volture eggs, and any partner is the volture itself.
            PrefabTools.ReplaceReferences(breeding, typeof(GameObject), henBreeding.m_offspring, egg);
            breeding.m_offspring = egg;
        }

        private static GameObject FindPrefab(ZNetScene scene, string name)
        {
            GameObject prefab = scene.GetPrefab(name);
            if (prefab == null)
            {
                VoltureTamingPlugin.Log.LogWarning($"Prefab '{name}' not found; check the names in the config.");
            }

            return prefab;
        }
    }
}

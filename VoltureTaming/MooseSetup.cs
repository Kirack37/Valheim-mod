using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace VoltureTaming
{
    /// <summary>
    /// When a world loads, makes the moose of the Deep North tameable, commandable (follow / stay) and able to breed
    /// calves that grow into moose. Whatever the game already gives the moose is kept: only the missing parts are
    /// added, borrowing the boar's setup (a tameable animal that breeds young that grow up).
    /// </summary>
    [HarmonyPatch(typeof(ZNetScene), "Awake")]
    internal static class MooseSetup
    {
        private const string Template = "Boar";
        private const string TemplateYoung = "Boar_piggy";

        [HarmonyPostfix]
        private static void Postfix(ZNetScene __instance)
        {
            if (!VoltureTamingPlugin.MooseEnabled.Value)
            {
                return;
            }

            GameObject moose = PrefabTools.FindPrefab(__instance, VoltureTamingPlugin.MoosePrefab.Value);
            GameObject boar = PrefabTools.FindPrefab(__instance, Template);
            if (moose == null || boar == null)
            {
                return;
            }

            var report = new List<string>();
            Tameable tameable = MakeTameable(__instance, moose, boar, report);
            if (tameable != null && VoltureTamingPlugin.MooseBreeding.Value)
            {
                MakeBreeder(__instance, moose, boar, report);
            }

            VoltureTamingPlugin.Log.LogInfo($"Moose setup: {string.Join("; ", report)}");
        }

        private static Tameable MakeTameable(ZNetScene scene, GameObject moose, GameObject boar, List<string> report)
        {
            MonsterAI ai = moose.GetComponent<MonsterAI>();
            Tameable boarTaming = boar.GetComponent<Tameable>();
            if (ai == null || boarTaming == null)
            {
                VoltureTamingPlugin.Log.LogWarning("Could not make moose tameable: the moose or the boar changed.");
                return null;
            }

            Tameable tameable = moose.GetComponent<Tameable>();
            if (tameable == null)
            {
                tameable = moose.AddComponent<Tameable>();
                // Saddles belong to the game's own rideable setup; a borrowed one would point at another creature.
                PrefabTools.CopyFields(boarTaming, tameable, field => field.Name.ToLowerInvariant().Contains("addle"));
                tameable.m_tamingTime = VoltureTamingPlugin.MooseTamingTime.Value;
                report.Add("taming added");
            }
            else
            {
                report.Add("already tameable in the game");
            }

            tameable.m_commandable = VoltureTamingPlugin.MooseCommandable.Value;
            report.Add(tameable.m_commandable ? "follows on command" : "does not follow");

            if (ai.m_consumeItems != null && ai.m_consumeItems.Count > 0)
            {
                report.Add($"eats what the game says ({ai.m_consumeItems.Count} items)");
                return tameable;
            }

            var food = new List<ItemDrop>();
            var unknown = new List<string>();
            foreach (string name in PrefabTools.ParseNames(VoltureTamingPlugin.MooseFood.Value))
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
                VoltureTamingPlugin.Log.LogInfo($"Ignored unknown moose food: {string.Join(", ", unknown)}");
            }

            ai.m_consumeItems = food;
            MonsterAI boarAI = boar.GetComponent<MonsterAI>();
            if (boarAI != null)
            {
                ai.m_consumeSearchInterval = boarAI.m_consumeSearchInterval;
                // A moose is much bigger than a boar: it has to reach food further from its centre.
                ai.m_consumeSearchRange = Mathf.Max(boarAI.m_consumeSearchRange, 15f);
                ai.m_consumeRange = Mathf.Max(boarAI.m_consumeRange, 2.5f);
            }

            report.Add($"food set ({food.Count} items)");
            return tameable;
        }

        private static void MakeBreeder(ZNetScene scene, GameObject moose, GameObject boar, List<string> report)
        {
            GameObject calf = PrefabTools.FindPrefab(scene, VoltureTamingPlugin.MooseCalfPrefab.Value);
            if (calf == null)
            {
                return;
            }

            if (moose.GetComponent<Procreation>() == null)
            {
                Procreation boarBreeding = boar.GetComponent<Procreation>();
                if (boarBreeding == null)
                {
                    VoltureTamingPlugin.Log.LogWarning("Could not let moose breed: the boar no longer breeds.");
                    return;
                }

                Procreation breeding = moose.AddComponent<Procreation>();
                PrefabTools.CopyFields(boarBreeding, breeding);
                // The boar's references point at boars: its young become moose calves, and the partner is the moose itself.
                PrefabTools.ReplaceReferences(breeding, typeof(GameObject), boarBreeding.m_offspring, calf);
                breeding.m_offspring = calf;
                // Moose are big: give the calf room so it does not spawn inside its parent.
                breeding.m_spawnOffset = Mathf.Max(breeding.m_spawnOffset, 3f);
                report.Add("breeding added");
            }
            else
            {
                report.Add("already breeds in the game");
            }

            Growup growup = calf.GetComponent<Growup>();
            if (growup == null)
            {
                GameObject piggy = PrefabTools.FindPrefab(scene, TemplateYoung);
                Growup piggyGrowup = piggy != null ? piggy.GetComponent<Growup>() : null;
                if (piggyGrowup == null)
                {
                    VoltureTamingPlugin.Log.LogWarning("Moose calves will not grow up: the piglet changed.");
                    return;
                }

                growup = calf.AddComponent<Growup>();
                PrefabTools.CopyFields(piggyGrowup, growup);
                growup.m_altGrownPrefabs = null;
                growup.m_grownPrefab = moose;
                growup.m_growTime = VoltureTamingPlugin.MooseGrowTime.Value;
                growup.m_inheritTame = true;
                report.Add("calves grow up");
            }
            else
            {
                report.Add("calves already grow up in the game");
            }
        }
    }
}

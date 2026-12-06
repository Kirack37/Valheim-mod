using HarmonyLib;
using UnityEngine;

namespace VoltureTaming
{
    /// <summary>
    /// Added to every volture egg lying in the world. Its owner keeps the incubation start time in the egg's
    /// network data and, once the egg is ready, replaces it with a volture.
    /// </summary>
    internal class EggHatcher : MonoBehaviour
    {
        private const string IncubationStartKey = "VoltureTaming_incubationStart";
        private const float UpdateInterval = 5f;

        private ZNetView m_nview;
        private ItemDrop m_item;

        private void Start()
        {
            m_nview = GetComponent<ZNetView>();
            m_item = GetComponent<ItemDrop>();
            InvokeRepeating(nameof(IncubationUpdate), Random.Range(UpdateInterval, UpdateInterval * 2f), UpdateInterval);
        }

        public string Status()
        {
            if (m_nview == null || !m_nview.IsValid())
            {
                return "";
            }

            return Incubation.Describe(m_nview.GetZDO().GetFloat(IncubationStartKey), m_item.m_itemData.m_stack, IsWarm(),
                VoltureTamingPlugin.HatchRequiresHeat.Value, ZNet.instance.GetTimeSeconds(),
                VoltureTamingPlugin.HatchTime.Value, VoltureTamingPlugin.IsSpanish());
        }

        private void IncubationUpdate()
        {
            if (m_nview == null || !m_nview.IsValid() || !m_nview.IsOwner())
            {
                return;
            }

            double now = ZNet.instance.GetTimeSeconds();
            ZDO zdo = m_nview.GetZDO();
            bool canIncubate = Incubation.CanIncubate(m_item.m_itemData.m_stack, IsWarm(),
                VoltureTamingPlugin.HatchRequiresHeat.Value);
            float start = Incubation.NextStart(zdo.GetFloat(IncubationStartKey), canIncubate, now);
            zdo.Set(IncubationStartKey, start);

            if (Incubation.IsReady(start, now, VoltureTamingPlugin.HatchTime.Value))
            {
                Hatch();
            }
        }

        private bool IsWarm()
        {
            return EffectArea.IsPointInsideArea(transform.position, EffectArea.Type.Heat, 0.5f) != null;
        }

        private void Hatch()
        {
            GameObject prefab = ZNetScene.instance.GetPrefab(VoltureTamingPlugin.CreaturePrefab.Value);
            if (prefab == null)
            {
                return;
            }

            GameObject creature = Instantiate(prefab, transform.position + Vector3.up, Quaternion.identity);
            Character character = creature.GetComponent<Character>();
            if (character != null)
            {
                character.SetTamed(VoltureTamingPlugin.HatchTamed.Value);
                character.SetLevel(Mathf.Max(1, m_item.m_itemData.m_quality));
            }

            m_nview.Destroy();
        }

        [HarmonyPatch(typeof(ItemDrop), "Awake")]
        private static class AttachToEggs
        {
            private static void Postfix(ItemDrop __instance)
            {
                // Leave the egg alone if the game itself ever makes it hatch.
                if (VoltureTamingPlugin.HatchEggs.Value &&
                    string.Equals(PrefabTools.PrefabName(__instance.name), VoltureTamingPlugin.EggPrefab.Value,
                        System.StringComparison.OrdinalIgnoreCase) &&
                    __instance.GetComponent("EggGrow") == null && __instance.GetComponent<EggHatcher>() == null)
                {
                    __instance.gameObject.AddComponent<EggHatcher>();

                    // When a loaded area holds many dropped items, the game merges nearby identical items into one
                    // stack, which would stop eggs placed one by one from incubating. Eggs are also left out of auto
                    // pickup (and so of item magnets), like chicken eggs: pick them up with the use key.
                    __instance.m_itemData.m_shared.m_autoStack = false;
                    __instance.m_autoPickup = false;
                }
            }
        }

        [HarmonyPatch(typeof(ItemDrop), nameof(ItemDrop.GetHoverText))]
        private static class ShowStatus
        {
            private static void Postfix(ItemDrop __instance, ref string __result)
            {
                EggHatcher hatcher = __instance.GetComponent<EggHatcher>();
                if (hatcher != null)
                {
                    __result += "\n" + hatcher.Status();
                }
            }
        }
    }
}

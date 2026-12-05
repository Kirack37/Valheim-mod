using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace QuickDeposit
{
    /// <summary>
    /// Moves finished food from cooking stations and ovens into nearby containers before it burns.
    /// </summary>
    [HarmonyPatch(typeof(CookingStation), "UpdateCooking")]
    internal static class CookedFoodCollector
    {
        private static readonly AccessTools.FieldRef<CookingStation, ZNetView> StationNView =
            AccessTools.FieldRefAccess<CookingStation, ZNetView>("m_nview");

        // Called through reflection because their signatures differ between game versions.
        private static readonly MethodInfo GetSlotMethod = AccessTools.Method(typeof(CookingStation), "GetSlot");
        private static readonly MethodInfo SetSlotMethod = AccessTools.Method(typeof(CookingStation), "SetSlot");
        private static readonly FieldInfo WorldLevel = AccessTools.Field(typeof(Game), "m_worldLevel");

        [HarmonyPostfix]
        private static void Postfix(CookingStation __instance)
        {
            if (QuickDepositPlugin.AutoStoreCookedFood.Value && Player.m_localPlayer != null)
            {
                Collect(__instance, () => NearbyContainers.Find(__instance.transform.position,
                    QuickDepositPlugin.CookedFoodRange.Value));
            }
        }

        /// <summary>Stores every finished item of the station and returns how many were stored.</summary>
        internal static int Collect(CookingStation station, Func<List<Container>> findContainers)
        {
            // Only the owner of the station runs the cooking, and only it may change the slots.
            ZNetView nview = StationNView(station);
            if (nview == null || !nview.IsValid() || !nview.IsOwner())
            {
                return 0;
            }

            int stored = 0;
            List<Container> containers = null;
            for (int slot = 0; slot < station.m_slots.Length; slot++)
            {
                string itemName = GetSlotItem(station, slot);
                if (!IsCooked(station, itemName))
                {
                    continue;
                }

                containers = containers ?? findContainers();
                if (StoreCookedItem(itemName, containers))
                {
                    ClearSlot(station, slot);
                    stored++;
                }
            }

            return stored;
        }

        private static bool StoreCookedItem(string itemName, List<Container> containers)
        {
            ItemDrop.ItemData item = CreateItem(itemName);
            if (item == null)
            {
                return false;
            }

            // Prefer topping up the stacks of that food, then empty slots of containers that already hold it,
            // and finally (optionally) any container with a free slot.
            return NearbyContainers.Store(item, 1, containers, true, false) == 1 ||
                   NearbyContainers.Store(item, 1, containers, true, true) == 1 ||
                   (QuickDepositPlugin.CookedFoodAnyContainer.Value &&
                    NearbyContainers.Store(item, 1, containers, false, true) == 1);
        }

        private static ItemDrop.ItemData CreateItem(string itemName)
        {
            var prefab = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab(itemName) : null;
            ItemDrop drop = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
            if (drop == null)
            {
                return null;
            }

            ItemDrop.ItemData item = drop.m_itemData.Clone();
            item.m_dropPrefab = prefab;
            item.m_stack = 1;
            if (WorldLevel != null)
            {
                item.m_worldLevel = Convert.ToInt32(WorldLevel.GetValue(null));
            }

            return item;
        }

        // A slot holds the cooked result of a conversion only once it is done; burnt food is the overcooked item.
        private static bool IsCooked(CookingStation station, string itemName)
        {
            if (string.IsNullOrEmpty(itemName))
            {
                return false;
            }

            foreach (CookingStation.ItemConversion conversion in station.m_conversion)
            {
                if (conversion.m_to != null && conversion.m_to.name == itemName &&
                    (conversion.m_from == null || conversion.m_from.name != itemName))
                {
                    return true;
                }
            }

            return false;
        }

        private static string GetSlotItem(CookingStation station, int slot)
        {
            var args = new object[GetSlotMethod.GetParameters().Length];
            args[0] = slot;
            object result = GetSlotMethod.Invoke(station, args);
            if (result is string itemName)
            {
                return itemName;
            }

            // Some versions return the item name through an out parameter instead.
            for (int i = 1; i < args.Length; i++)
            {
                if (args[i] is string outName)
                {
                    return outName;
                }
            }

            return null;
        }

        // Same as taking the food by hand: empty item name, no cooking time, status "not done".
        private static void ClearSlot(CookingStation station, int slot)
        {
            ParameterInfo[] parameters = SetSlotMethod.GetParameters();
            var args = new object[parameters.Length];
            args[0] = slot;
            for (int i = 1; i < parameters.Length; i++)
            {
                Type type = parameters[i].ParameterType;
                args[i] = type == typeof(string) ? "" : Activator.CreateInstance(type);
            }

            SetSlotMethod.Invoke(station, args);
        }
    }
}

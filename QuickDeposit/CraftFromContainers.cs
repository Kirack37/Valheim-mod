using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace QuickDeposit
{
    /// <summary>
    /// Lets crafting stations (workbench, forge, cauldron, food preparation table...) use materials from nearby
    /// containers. While the crafting panel checks or consumes materials, the player's inventory also counts the
    /// items in those containers, and whatever the inventory lacks is taken from them.
    /// </summary>
    internal static class CraftFromContainers
    {
        private const float CacheSeconds = 0.5f;

        // Methods of the crafting panel. Building has its own scope below; anywhere else the player's inventory
        // behaves as usual (eating, repairing, trading...).
        private static readonly HashSet<string> CraftingMethods = new HashSet<string>
        {
            "UpdateCraftingPanel", "UpdateRecipeList", "UpdateRecipe", "SetupRequirementList", "OnCraftPressed", "DoCrafting",
        };

        private static int s_craftingDepth;
        private static int s_buildingDepth;
        private static List<Container> s_containers;
        private static float s_containersTime;

        /// <summary>
        /// Takes from the containers whatever the inventory lacks and returns how many items the inventory itself
        /// must still give.
        /// </summary>
        internal static int TakeShortfall(Inventory inventory, string name, int quality, int amount, List<Container> containers)
        {
            int inInventory = inventory.GetAllItems()
                .Where(item => item.m_shared.m_name == name && (quality < 0 || item.m_quality == quality))
                .Sum(item => item.m_stack);
            int missing = amount - inInventory;
            if (missing <= 0)
            {
                return amount;
            }

            return amount - NearbyContainers.Take(name, quality, missing, containers);
        }

        private static bool IsActiveFor(Inventory inventory)
        {
            bool inScope = (s_craftingDepth > 0 && QuickDepositPlugin.CraftFromContainersEnabled.Value) ||
                           s_buildingDepth > 0;
            return inScope && Player.m_localPlayer != null && inventory == Player.m_localPlayer.GetInventory();
        }

        private static List<Container> Containers(bool refresh)
        {
            // The crafting panel counts materials every frame, so the container list is reused for a moment.
            if (refresh || s_containers == null || Time.time - s_containersTime > CacheSeconds ||
                s_containers.Any(container => container == null))
            {
                s_containers = NearbyContainers.Find(Player.m_localPlayer.transform.position,
                    QuickDepositPlugin.CraftRange.Value);
                s_containersTime = Time.time;
            }

            return s_containers;
        }

        private static bool StartsWith(MethodInfo method, params System.Type[] types)
        {
            ParameterInfo[] parameters = method.GetParameters();
            return parameters.Length >= types.Length &&
                   types.Select((type, i) => parameters[i].ParameterType == type).All(match => match);
        }

        [HarmonyPatch]
        private static class CraftingScope
        {
            private static IEnumerable<MethodBase> TargetMethods()
            {
                return AccessTools.GetDeclaredMethods(typeof(InventoryGui))
                    .Where(method => CraftingMethods.Contains(method.Name))
                    .Cast<MethodBase>();
            }

            private static void Prefix()
            {
                s_craftingDepth++;
            }

            private static void Finalizer()
            {
                s_craftingDepth--;
            }
        }

        // Building with the hammer: the piece menu (which pieces can be built, and the "have / need" amounts of the
        // selected one) and placing a piece, which checks and then consumes its materials.
        [HarmonyPatch]
        private static class BuildingScope
        {
            private static IEnumerable<MethodBase> TargetMethods()
            {
                MethodBase placement = AccessTools.Method(typeof(Player), "UpdatePlacement");
                MethodBase haveRequirements = AccessTools.Method(typeof(Player), nameof(Player.HaveRequirements),
                    new[] { typeof(Piece), typeof(Player.RequirementMode) });
                MethodBase pieceInfo = AccessTools.Method(typeof(Hud), "SetupPieceInfo");
                return new[] { placement, haveRequirements, pieceInfo }.Where(method => method != null);
            }

            private static void Prefix(out bool __state)
            {
                __state = QuickDepositPlugin.BuildFromContainers.Value;
                if (__state)
                {
                    s_buildingDepth++;
                }
            }

            private static void Finalizer(bool __state)
            {
                if (__state)
                {
                    s_buildingDepth--;
                }
            }
        }

        // Inventory.CountItems(string name, int quality, ...)
        [HarmonyPatch]
        private static class CountItemsPatch
        {
            private static MethodBase TargetMethod()
            {
                return AccessTools.GetDeclaredMethods(typeof(Inventory))
                    .First(method => method.Name == "CountItems" && StartsWith(method, typeof(string), typeof(int)));
            }

            private static void Postfix(Inventory __instance, string __0, int __1, ref int __result)
            {
                if (__0 != null && IsActiveFor(__instance))
                {
                    __result += NearbyContainers.Count(__0, __1, Containers(false));
                }
            }
        }

        // Inventory.RemoveItem(string name, int amount, int itemQuality, ...), used to pay for a recipe.
        [HarmonyPatch]
        private static class RemoveItemPatch
        {
            private static MethodBase TargetMethod()
            {
                return AccessTools.GetDeclaredMethods(typeof(Inventory))
                    .First(method => method.Name == "RemoveItem" &&
                                     StartsWith(method, typeof(string), typeof(int), typeof(int)));
            }

            private static void Prefix(Inventory __instance, string __0, ref int __1, int __2)
            {
                if (__1 > 0 && IsActiveFor(__instance))
                {
                    __1 = TakeShortfall(__instance, __0, __2, __1, Containers(true));
                }
            }
        }
    }
}

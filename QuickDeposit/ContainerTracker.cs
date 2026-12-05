using System.Collections.Generic;
using HarmonyLib;

namespace QuickDeposit
{
    /// <summary>
    /// Keeps track of every container that has been loaded into the world, so we do not have to
    /// search the whole scene each time the deposit key is pressed.
    /// </summary>
    [HarmonyPatch(typeof(Container), "Awake")]
    internal static class ContainerTracker
    {
        private static readonly HashSet<Container> Tracked = new HashSet<Container>();

        public static IEnumerable<Container> Containers
        {
            get
            {
                // Unity reports destroyed objects as null.
                Tracked.RemoveWhere(container => container == null);
                return Tracked;
            }
        }

        [HarmonyPostfix]
        private static void Postfix(Container __instance)
        {
            Tracked.Add(__instance);
        }
    }
}

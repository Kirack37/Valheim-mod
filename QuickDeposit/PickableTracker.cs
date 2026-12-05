using System.Collections.Generic;
using HarmonyLib;

namespace QuickDeposit
{
    /// <summary>
    /// Keeps track of every pickable (crops, berry bushes, mushrooms, flint...) that has been loaded into the world.
    /// </summary>
    [HarmonyPatch(typeof(Pickable), "Awake")]
    internal static class PickableTracker
    {
        private static readonly HashSet<Pickable> Tracked = new HashSet<Pickable>();

        public static IEnumerable<Pickable> Pickables
        {
            get
            {
                // Unity reports destroyed objects as null.
                Tracked.RemoveWhere(pickable => pickable == null);
                return Tracked;
            }
        }

        [HarmonyPostfix]
        private static void Postfix(Pickable __instance)
        {
            Tracked.Add(__instance);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace QuickDeposit
{
    /// <summary>
    /// Harvest key: picks every ready pickable around the player so its items drop to the ground, then turns on a
    /// magnet for a few seconds that pulls the items lying around (crops, creature loot...) to the player.
    /// </summary>
    internal static class Harvester
    {
        // The magnet widens the game's own auto-pickup radius, so carry weight and inventory space still apply.
        private static readonly AccessTools.FieldRef<Player, float> AutoPickupRange =
            AccessTools.FieldRefAccess<Player, float>("m_autoPickupRange");

        private static readonly FieldInfo PickedField = AccessTools.Field(typeof(Pickable), "m_picked");

        private static Player s_magnetPlayer;
        private static float s_originalRange;
        private static float s_magnetEndTime;

        public static void HarvestAndAttract(Player player)
        {
            int harvested = 0;
            if (QuickDepositPlugin.HarvestPickables.Value)
            {
                Vector3 center = player.transform.position;
                float range = QuickDepositPlugin.HarvestRange.Value;
                harvested = Harvest(player,
                    PickableTracker.Pickables.Where(pickable => Vector3.Distance(center, pickable.transform.position) <= range),
                    QuickDepositPlugin.ParseNames(QuickDepositPlugin.ExcludedPickables.Value));
            }

            StartMagnet(player, Time.time);

            int seconds = Mathf.RoundToInt(QuickDepositPlugin.MagnetDuration.Value);
            player.Message(MessageHud.MessageType.Center, harvested > 0
                ? string.Format(QuickDepositPlugin.Text("Cosechado(s) {0} · imán activado ({1} s)", "Harvested {0} · magnet on ({1} s)"),
                    harvested, seconds)
                : string.Format(QuickDepositPlugin.Text("Imán activado ({0} s)", "Magnet on ({0} s)"), seconds));
        }

        /// <summary>Picks every ready pickable, exactly as if the player used it, and returns how many were picked.</summary>
        internal static int Harvest(Player player, IEnumerable<Pickable> pickables, HashSet<string> excluded)
        {
            int harvested = 0;
            foreach (Pickable pickable in pickables.ToList())
            {
                if (PickedField != null && (bool)PickedField.GetValue(pickable))
                {
                    continue;
                }

                if (excluded.Contains(PrefabName(pickable)))
                {
                    continue;
                }

                // Decorations a player placed by hand. Crops grow into a new object without a builder, so they still count.
                if (QuickDepositPlugin.IgnorePlayerPlacedPickables.Value)
                {
                    Piece piece = pickable.GetComponent<Piece>();
                    if (piece != null && piece.IsPlacedByPlayer())
                    {
                        continue;
                    }
                }

                // Same rule as building or opening chests: respect wards you have no access to.
                if (!PrivateArea.CheckAccess(pickable.transform.position, 0f, false, false))
                {
                    continue;
                }

                // The owner of the pickable drops its items on the ground, like when picking it by hand.
                pickable.Interact(player, false, false);
                harvested++;
            }

            return harvested;
        }

        internal static void StartMagnet(Player player, float now)
        {
            if (!ReferenceEquals(s_magnetPlayer, player))
            {
                StopMagnet();
                s_magnetPlayer = player;
                s_originalRange = AutoPickupRange(player);
            }

            // Pressing the key again while the magnet is on just extends it.
            AutoPickupRange(player) = Math.Max(s_originalRange, QuickDepositPlugin.MagnetRange.Value);
            s_magnetEndTime = now + QuickDepositPlugin.MagnetDuration.Value;
        }

        internal static void UpdateMagnet(float now)
        {
            if (ReferenceEquals(s_magnetPlayer, null) || now < s_magnetEndTime)
            {
                return;
            }

            // A player that left the world compares equal to null; its radius went away with it.
            if (s_magnetPlayer != null)
            {
                s_magnetPlayer.Message(MessageHud.MessageType.TopLeft, QuickDepositPlugin.Text("Imán desactivado", "Magnet off"));
            }

            StopMagnet();
        }

        private static void StopMagnet()
        {
            if (s_magnetPlayer != null)
            {
                AutoPickupRange(s_magnetPlayer) = s_originalRange;
            }

            s_magnetPlayer = null;
        }

        private static string PrefabName(Pickable pickable)
        {
            return pickable.name.Replace("(Clone)", "").Trim();
        }
    }
}

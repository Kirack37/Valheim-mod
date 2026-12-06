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

        // A planted patch: the plants around one spread clearly in two directions, not just along a row.
        private const int MinPatchPlants = 3;
        private const float MinPatchWidth = 0.3f;
        private const float MinPatchWidthRatio = 0.35f;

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
            List<string> patchKinds = QuickDepositPlugin.ParseNames(QuickDepositPlugin.PatchKinds.Value).ToList();
            List<Vector3> patchPlants = PickableTracker.Pickables
                .Where(pickable => IsPlacedByPlayer(pickable) && IsPatchKind(pickable, patchKinds))
                .Select(pickable => pickable.transform.position)
                .ToList();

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
                // Berry bushes, mushrooms... planted in a patch are a small farm and are harvested; alone or in a single
                // row they are decoration.
                if (QuickDepositPlugin.IgnorePlayerPlacedPickables.Value && IsPlacedByPlayer(pickable) &&
                    !(IsPatchKind(pickable, patchKinds) &&
                      InPatch(pickable.transform.position, patchPlants, QuickDepositPlugin.PatchRadius.Value)))
                {
                    continue;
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

        private static bool IsPlacedByPlayer(Pickable pickable)
        {
            Piece piece = pickable.GetComponent<Piece>();
            return piece != null && piece.IsPlacedByPlayer();
        }

        private static bool IsPatchKind(Pickable pickable, List<string> kinds)
        {
            string name = PrefabName(pickable);
            return kinds.Any(kind => name.IndexOf(kind, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        /// <summary>
        /// True if the plants within <paramref name="radius"/> of <paramref name="position"/> spread in two directions
        /// (a patch of several rows), false if they are alone or lie along one row, straight or curved.
        /// </summary>
        internal static bool InPatch(Vector3 position, List<Vector3> plants, float radius)
        {
            var near = plants.Where(plant => Vector2.Distance(new Vector2(plant.x, plant.z), new Vector2(position.x, position.z)) <= radius)
                .ToList();
            if (near.Count < MinPatchPlants)
            {
                return false;
            }

            // Spread along the two main directions of the group (square roots of the covariance eigenvalues).
            float meanX = near.Average(plant => plant.x);
            float meanZ = near.Average(plant => plant.z);
            float xx = near.Average(plant => (plant.x - meanX) * (plant.x - meanX));
            float zz = near.Average(plant => (plant.z - meanZ) * (plant.z - meanZ));
            float xz = near.Average(plant => (plant.x - meanX) * (plant.z - meanZ));
            float half = (xx + zz) / 2f;
            float delta = Mathf.Sqrt((xx - zz) * (xx - zz) / 4f + xz * xz);
            float narrow = Mathf.Sqrt(Mathf.Max(half - delta, 0f));
            float wide = Mathf.Sqrt(half + delta);
            return narrow >= MinPatchWidth && narrow >= MinPatchWidthRatio * wide;
        }

        private static string PrefabName(Pickable pickable)
        {
            return pickable.name.Replace("(Clone)", "").Trim();
        }
    }
}

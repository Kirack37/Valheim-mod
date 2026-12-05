using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace QuickDeposit
{
    /// <summary>
    /// Finds the containers the local player may use around a point, and moves items in and out of them
    /// in a way that is safe in multiplayer.
    /// </summary>
    internal static class NearbyContainers
    {
        private static readonly AccessTools.FieldRef<Container, ZNetView> ContainerNView =
            AccessTools.FieldRefAccess<Container, ZNetView>("m_nview");

        private static readonly AccessTools.FieldRef<InventoryGui, Container> CurrentContainer =
            AccessTools.FieldRefAccess<InventoryGui, Container>("m_currentContainer");

        // Private since Valheim 1.0.x; public in older versions. AccessTools finds it either way.
        private static readonly MethodInfo ContainerCheckAccess =
            AccessTools.Method(typeof(Container), "CheckAccess", new[] { typeof(long) });

        private static readonly MethodInfo ContainerLoad = AccessTools.Method(typeof(Container), "Load", Type.EmptyTypes);

        /// <summary>Usable containers within range of <paramref name="center"/>, nearest first.</summary>
        public static List<Container> Find(Vector3 center, float range)
        {
            var containers = new List<Container>();
            if (Player.m_localPlayer == null || Game.instance == null)
            {
                return containers;
            }

            long playerId = Game.instance.GetPlayerProfile().GetPlayerID();
            Container openContainer = OpenContainer();

            foreach (Container container in ContainerTracker.Containers)
            {
                if (Vector3.Distance(center, container.transform.position) <= range &&
                    CanUse(container, playerId, openContainer))
                {
                    // Make sure we work with the latest contents received from the network.
                    ContainerLoad?.Invoke(container, null);
                    containers.Add(container);
                }
            }

            containers.Sort((a, b) => Vector3.Distance(center, a.transform.position)
                .CompareTo(Vector3.Distance(center, b.transform.position)));
            return containers;
        }

        /// <summary>The container the local player has open in the inventory screen, if any.</summary>
        public static Container OpenContainer()
        {
            return InventoryGui.instance != null && InventoryGui.IsVisible() ? CurrentContainer(InventoryGui.instance) : null;
        }

        /// <summary>
        /// Puts up to <paramref name="amount"/> copies of <paramref name="item"/> into the containers, in order,
        /// and returns how many were stored. The caller removes that many from wherever the item came from.
        /// </summary>
        public static int Store(ItemDrop.ItemData item, int amount, List<Container> containers, bool requireStock,
            bool useEmptySlots, HashSet<Container> usedContainers = null)
        {
            int stored = 0;
            foreach (Container container in containers)
            {
                if (stored >= amount)
                {
                    break;
                }

                Inventory inventory = container.GetInventory();
                if (requireStock && !ContainsItemNamed(inventory, item.m_shared.m_name))
                {
                    continue;
                }

                int toAdd = Math.Min(amount - stored, FreeSpaceFor(inventory, item, useEmptySlots));
                if (toAdd <= 0)
                {
                    continue;
                }

                int added = AddToContainer(container, item, toAdd);
                if (added > 0)
                {
                    stored += added;
                    usedContainers?.Add(container);
                }
            }

            return stored;
        }

        /// <summary>Removes up to <paramref name="amount"/> matching items from the containers and returns how many were removed.</summary>
        public static int Take(string name, int quality, int amount, List<Container> containers)
        {
            int taken = 0;
            foreach (Container container in containers)
            {
                Inventory inventory = container.GetInventory();
                foreach (ItemDrop.ItemData item in inventory.GetAllItems().Where(i => Matches(i, name, quality)).ToList())
                {
                    if (taken >= amount)
                    {
                        return taken;
                    }

                    int toRemove = Math.Min(item.m_stack, amount - taken);
                    ClaimOwnership(container);
                    inventory.RemoveItem(item, toRemove);
                    taken += toRemove;
                }
            }

            return taken;
        }

        public static int Count(string name, int quality, List<Container> containers)
        {
            int count = 0;
            foreach (Container container in containers)
            {
                count += container.GetInventory().GetAllItems().Where(i => Matches(i, name, quality)).Sum(i => i.m_stack);
            }

            return count;
        }

        private static int AddToContainer(Container container, ItemDrop.ItemData item, int amount)
        {
            ClaimOwnership(container);

            Inventory inventory = container.GetInventory();
            string name = item.m_shared.m_name;
            int before = Count(inventory, name);

            ItemDrop.ItemData copy = item.Clone();
            copy.m_stack = amount;
            inventory.AddItem(copy);

            // Report exactly what landed in the container, so the caller can never duplicate or lose items.
            return Count(inventory, name) - before;
        }

        // Only the owner of a container may save its contents, so take ownership before writing.
        internal static void ClaimOwnership(Container container)
        {
            ZNetView nview = ContainerNView(container);
            if (!nview.IsOwner())
            {
                nview.ClaimOwnership();
            }
        }

        private static bool CanUse(Container container, long playerId, Container openContainer)
        {
            ZNetView nview = ContainerNView(container);
            if (nview == null || !nview.IsValid() || container.GetInventory() == null)
            {
                return false;
            }

            if (container.GetComponent<TombStone>() != null)
            {
                return false;
            }

            if (!QuickDepositPlugin.IncludeCartsAndShips.Value &&
                (container.GetComponentInParent<Vagon>() != null || container.GetComponentInParent<Ship>() != null))
            {
                return false;
            }

            if (QuickDepositPlugin.OnlyPlayerBuiltContainers.Value)
            {
                Piece piece = container.GetComponentInParent<Piece>();
                if (piece == null || !piece.IsPlacedByPlayer())
                {
                    return false;
                }
            }

            // Same access rules as opening the container by hand: wards and private chests.
            if (container.m_checkGuardStone && !PrivateArea.CheckAccess(container.transform.position, 0f, false, false))
            {
                return false;
            }

            if (!HasPrivacyAccess(container, playerId))
            {
                return false;
            }

            // Never touch a container another player has open. The one we have open ourselves is fine.
            bool inUse = container.IsInUse() || nview.GetZDO().GetInt("InUse") == 1;
            return container == openContainer || !inUse;
        }

        private static bool HasPrivacyAccess(Container container, long playerId)
        {
            if (ContainerCheckAccess != null)
            {
                return (bool)ContainerCheckAccess.Invoke(container, new object[] { playerId });
            }

            // Fallback with the game's rules: public is open, private only for its builder, anything else closed.
            switch (container.m_privacy)
            {
                case Container.PrivacySetting.Public:
                    return true;
                case Container.PrivacySetting.Private:
                    Piece piece = container.GetComponent<Piece>();
                    return piece != null && piece.GetCreator() == playerId;
                default:
                    return false;
            }
        }

        private static int FreeSpaceFor(Inventory inventory, ItemDrop.ItemData item, bool useEmptySlots)
        {
            int space = 0;
            foreach (ItemDrop.ItemData other in inventory.GetAllItems())
            {
                if (other.m_shared.m_name == item.m_shared.m_name && other.m_quality == item.m_quality &&
                    other.m_worldLevel == item.m_worldLevel)
                {
                    space += Math.Max(0, other.m_shared.m_maxStackSize - other.m_stack);
                }
            }

            // Inventory.AddItem puts whatever does not fit on existing stacks into a single empty slot.
            if (useEmptySlots && inventory.GetEmptySlots() > 0)
            {
                space += item.m_shared.m_maxStackSize;
            }

            return space;
        }

        private static bool ContainsItemNamed(Inventory inventory, string name)
        {
            return inventory.GetAllItems().Any(item => item.m_shared.m_name == name);
        }

        private static int Count(Inventory inventory, string name)
        {
            return inventory.GetAllItems().Where(item => item.m_shared.m_name == name).Sum(item => item.m_stack);
        }

        private static bool Matches(ItemDrop.ItemData item, string name, int quality)
        {
            return item.m_shared.m_name == name && (quality < 0 || item.m_quality == quality);
        }
    }
}

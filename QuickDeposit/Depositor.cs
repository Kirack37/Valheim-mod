using System.Collections.Generic;
using System.Linq;

namespace QuickDeposit
{
    /// <summary>Stores the player's items in nearby containers that already hold the same item (deposit key).</summary>
    internal static class Depositor
    {
        // Weapons, tools and armor are never stored.
        internal static readonly HashSet<ItemDrop.ItemData.ItemType> GearTypes = new HashSet<ItemDrop.ItemData.ItemType>
        {
            ItemDrop.ItemData.ItemType.OneHandedWeapon,
            ItemDrop.ItemData.ItemType.TwoHandedWeapon,
            ItemDrop.ItemData.ItemType.TwoHandedWeaponLeft,
            ItemDrop.ItemData.ItemType.Bow,
            ItemDrop.ItemData.ItemType.Shield,
            ItemDrop.ItemData.ItemType.Torch,
            ItemDrop.ItemData.ItemType.Tool,
            ItemDrop.ItemData.ItemType.Attach_Atgeir,
            ItemDrop.ItemData.ItemType.Helmet,
            ItemDrop.ItemData.ItemType.Chest,
            ItemDrop.ItemData.ItemType.Legs,
            ItemDrop.ItemData.ItemType.Hands,
            ItemDrop.ItemData.ItemType.Shoulder,
            ItemDrop.ItemData.ItemType.Utility,
        };

        public static void DepositToNearbyContainers(Player player)
        {
            Inventory playerInventory = player.GetInventory();
            HashSet<string> excluded = QuickDepositPlugin.ParseNames(QuickDepositPlugin.ExcludedItems.Value);
            List<ItemDrop.ItemData> items = playerInventory.GetAllItems()
                .Where(item => IsStorable(item, excluded))
                .ToList();

            int storedItems = 0;
            var usedContainers = new HashSet<Container>();
            if (items.Count > 0)
            {
                List<Container> containers = NearbyContainers.Find(player.transform.position, QuickDepositPlugin.Range.Value);

                // First top up the stacks the containers already have, then (optionally) use their empty slots.
                storedItems += DepositItems(playerInventory, items, containers, false, usedContainers);
                if (QuickDepositPlugin.FillEmptySlots.Value)
                {
                    storedItems += DepositItems(playerInventory, items, containers, true, usedContainers);
                }
            }

            player.Message(MessageHud.MessageType.Center, storedItems > 0
                ? string.Format(QuickDepositPlugin.Text("Guardados {0} objetos en {1} cofre(s)", "Stored {0} items in {1} container(s)"),
                    storedItems, usedContainers.Count)
                : QuickDepositPlugin.Text("No hay nada que guardar en los cofres cercanos", "Nothing to store in nearby containers"));
        }

        private static int DepositItems(Inventory playerInventory, List<ItemDrop.ItemData> items,
            List<Container> containers, bool useEmptySlots, HashSet<Container> usedContainers)
        {
            int storedItems = 0;
            foreach (ItemDrop.ItemData item in items)
            {
                // A fully stored stack is removed from the inventory but keeps its last m_stack value.
                if (!playerInventory.ContainsItem(item))
                {
                    continue;
                }

                int stored = NearbyContainers.Store(item, item.m_stack, containers, true, useEmptySlots, usedContainers);
                if (stored > 0)
                {
                    playerInventory.RemoveItem(item, stored);
                    storedItems += stored;
                }
            }

            return storedItems;
        }

        private static bool IsStorable(ItemDrop.ItemData item, HashSet<string> excluded)
        {
            if (item.m_equipped)
            {
                return false;
            }

            if (QuickDepositPlugin.IgnoreHotbar.Value && item.m_gridPos.y == 0)
            {
                return false;
            }

            if (QuickDepositPlugin.IgnoreConsumables.Value &&
                item.m_shared.m_itemType == ItemDrop.ItemData.ItemType.Consumable)
            {
                return false;
            }

            if (GearTypes.Contains(item.m_shared.m_itemType))
            {
                return false;
            }

            // Catches any other kind of equipment (e.g. item types added by future game updates).
            if (item.IsEquipable() && item.m_shared.m_maxStackSize <= 1)
            {
                return false;
            }

            return item.m_dropPrefab == null || !excluded.Contains(item.m_dropPrefab.name);
        }
    }
}

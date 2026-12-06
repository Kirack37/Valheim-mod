using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace QuickDeposit
{
    /// <summary>Sort key: joins partial stacks and orders the open container and the player's inventory.</summary>
    internal static class Sorter
    {
        private static readonly MethodInfo InventoryChanged = AccessTools.Method(typeof(Inventory), "Changed");
        private static readonly FieldInfo CustomData = AccessTools.Field(typeof(ItemDrop.ItemData), "m_customData");
        private static readonly FieldInfo DragItem = AccessTools.Field(typeof(InventoryGui), "m_dragItem");

        // Item types in the order they appear after sorting; any other type (weapons, armor...) goes after them.
        private static readonly ItemDrop.ItemData.ItemType[] TypeOrder =
        {
            ItemDrop.ItemData.ItemType.Material,
            ItemDrop.ItemData.ItemType.Consumable,
            ItemDrop.ItemData.ItemType.Fish,
            ItemDrop.ItemData.ItemType.Ammo,
            ItemDrop.ItemData.ItemType.AmmoNonEquipable,
            ItemDrop.ItemData.ItemType.Trophy,
            ItemDrop.ItemData.ItemType.Misc,
        };

        public static void SortOpenInventories(Player player)
        {
            // Moving items around while one hangs from the mouse would leave it in a stale slot.
            if (InventoryGui.instance != null && DragItem != null && DragItem.GetValue(InventoryGui.instance) != null)
            {
                return;
            }

            Container container = NearbyContainers.OpenContainer();
            if (container != null && container.GetInventory() != null)
            {
                NearbyContainers.ClaimOwnership(container);
                Sort(container.GetInventory(), 0);
            }

            bool sortPlayer = QuickDepositPlugin.SortPlayerInventory.Value;
            if (sortPlayer)
            {
                Sort(player.GetInventory(), QuickDepositPlugin.SortHotbar.Value ? 0 : 1,
                    ParseKinds(QuickDepositPlugin.SortKeepInPlace.Value));
            }

            string message;
            if (container != null)
            {
                message = sortPlayer
                    ? QuickDepositPlugin.Text("Cofre e inventario ordenados", "Container and inventory sorted")
                    : QuickDepositPlugin.Text("Cofre ordenado", "Container sorted");
            }
            else
            {
                message = sortPlayer
                    ? QuickDepositPlugin.Text("Inventario ordenado", "Inventory sorted")
                    : QuickDepositPlugin.Text("Abre un cofre para ordenarlo", "Open a container to sort it");
            }

            player.Message(MessageHud.MessageType.TopLeft, message);
        }

        /// <summary>
        /// Joins partial stacks and places the items from <paramref name="firstRow"/> on, in sorted order. Items of the
        /// kinds in <paramref name="keepInPlace"/> are not touched, and the rest flow around them.
        /// </summary>
        internal static void Sort(Inventory inventory, int firstRow, HashSet<string> keepInPlace = null)
        {
            List<ItemDrop.ItemData> inRows = inventory.GetAllItems().Where(item => item.m_gridPos.y >= firstRow).ToList();
            var occupied = new HashSet<Vector2i>(inRows
                .Where(item => keepInPlace != null && keepInPlace.Contains(KindOf(item)))
                .Select(item => item.m_gridPos));
            List<ItemDrop.ItemData> items = inRows.Where(item => !occupied.Contains(item.m_gridPos)).ToList();
            if (items.Count == 0)
            {
                return;
            }

            MergeStacks(inventory, items);
            items.Sort(Compare);

            // Every item already had its own slot in these rows, and merging only makes them fewer, so they all fit.
            int width = inventory.GetWidth();
            int slot = firstRow * width;
            foreach (ItemDrop.ItemData item in items)
            {
                Vector2i position;
                do
                {
                    position = new Vector2i(slot % width, slot / width);
                    slot++;
                }
                while (occupied.Contains(position));

                item.m_gridPos = position;
            }

            // Refreshes the weight and the screen, and saves the container.
            if (InventoryChanged != null)
            {
                // Its optional parameters change between game versions: pass their default values, whatever they are.
                object[] args = InventoryChanged.GetParameters()
                    .Select(parameter => parameter.HasDefaultValue ? parameter.DefaultValue :
                        parameter.ParameterType.IsValueType ? Activator.CreateInstance(parameter.ParameterType) : null)
                    .ToArray();
                InventoryChanged.Invoke(inventory, args);
            }
        }

        private static void MergeStacks(Inventory inventory, List<ItemDrop.ItemData> items)
        {
            var stacks = new List<ItemDrop.ItemData>();
            foreach (ItemDrop.ItemData item in items.OrderByDescending(item => item.m_stack).ToList())
            {
                // Equipped items (e.g. the arrows in use) stay as they are.
                if (item.m_equipped || item.m_shared.m_maxStackSize <= 1)
                {
                    continue;
                }

                foreach (ItemDrop.ItemData stack in stacks)
                {
                    if (item.m_stack <= 0)
                    {
                        break;
                    }

                    if (stack.m_stack < stack.m_shared.m_maxStackSize && CanStack(stack, item))
                    {
                        int moved = Math.Min(stack.m_shared.m_maxStackSize - stack.m_stack, item.m_stack);
                        stack.m_stack += moved;
                        item.m_stack -= moved;
                    }
                }

                if (item.m_stack > 0)
                {
                    stacks.Add(item);
                }
                else
                {
                    items.Remove(item);
                    inventory.RemoveItem(item);
                }
            }
        }

        // Same rule as the game when it stacks items, plus any extra data the item carries.
        private static bool CanStack(ItemDrop.ItemData a, ItemDrop.ItemData b)
        {
            return a.m_shared.m_name == b.m_shared.m_name && a.m_quality == b.m_quality &&
                   a.m_worldLevel == b.m_worldLevel && SameCustomData(a, b);
        }

        private static bool SameCustomData(ItemDrop.ItemData a, ItemDrop.ItemData b)
        {
            var first = CustomData?.GetValue(a) as IDictionary;
            var second = CustomData?.GetValue(b) as IDictionary;
            int firstCount = first?.Count ?? 0;
            if (firstCount != (second?.Count ?? 0))
            {
                return false;
            }

            if (firstCount == 0)
            {
                return true;
            }

            foreach (DictionaryEntry entry in first)
            {
                if (!second.Contains(entry.Key) || !Equals(second[entry.Key], entry.Value))
                {
                    return false;
                }
            }

            return true;
        }

        private static HashSet<string> ParseKinds(string kinds)
        {
            return new HashSet<string>(kinds.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(kind => kind.Trim())
                .Where(kind => kind.Length > 0), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>The kind of an item, as named in the KeepInPlace option.</summary>
        private static string KindOf(ItemDrop.ItemData item)
        {
            ItemDrop.ItemData.ItemType type = item.m_shared.m_itemType;
            if (Depositor.GearTypes.Contains(type) || (item.IsEquipable() && item.m_shared.m_maxStackSize <= 1))
            {
                return "Equipment";
            }

            switch (type)
            {
                case ItemDrop.ItemData.ItemType.Consumable:
                    return "Consumables";
                case ItemDrop.ItemData.ItemType.Ammo:
                case ItemDrop.ItemData.ItemType.AmmoNonEquipable:
                    return "Ammo";
                case ItemDrop.ItemData.ItemType.Material:
                    return "Materials";
                case ItemDrop.ItemData.ItemType.Fish:
                    return "Fish";
                case ItemDrop.ItemData.ItemType.Trophy:
                    return "Trophies";
                default:
                    return "Misc";
            }
        }

        private static int Compare(ItemDrop.ItemData a, ItemDrop.ItemData b)
        {
            int result = TypeRank(a).CompareTo(TypeRank(b));
            if (result == 0)
            {
                result = string.Compare(QuickDepositPlugin.DisplayName(a), QuickDepositPlugin.DisplayName(b),
                    StringComparison.CurrentCultureIgnoreCase);
            }

            if (result == 0)
            {
                result = b.m_quality.CompareTo(a.m_quality);
            }

            return result != 0 ? result : b.m_stack.CompareTo(a.m_stack);
        }

        private static int TypeRank(ItemDrop.ItemData item)
        {
            int index = Array.IndexOf(TypeOrder, item.m_shared.m_itemType);
            return index >= 0 ? index : TypeOrder.Length + (int)item.m_shared.m_itemType;
        }
    }
}

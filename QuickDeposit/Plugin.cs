using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

namespace QuickDeposit
{
    [BepInPlugin(ModGuid, ModName, ModVersion)]
    public class QuickDepositPlugin : BaseUnityPlugin
    {
        public const string ModGuid = "kirack37.QuickDeposit";
        public const string ModName = "QuickDeposit";
        public const string ModVersion = "1.7.0";

        internal static ConfigEntry<KeyboardShortcut> DepositKey;
        internal static ConfigEntry<float> Range;
        internal static ConfigEntry<bool> FillEmptySlots;
        internal static ConfigEntry<bool> IgnoreHotbar;
        internal static ConfigEntry<bool> IgnoreConsumables;
        internal static ConfigEntry<bool> OnlyPlayerBuiltContainers;
        internal static ConfigEntry<bool> IncludeCartsAndShips;
        internal static ConfigEntry<string> ExcludedItems;

        internal static ConfigEntry<bool> AutoStoreCookedFood;
        internal static ConfigEntry<float> CookedFoodRange;
        internal static ConfigEntry<bool> CookedFoodAnyContainer;

        internal static ConfigEntry<bool> CraftFromContainersEnabled;
        internal static ConfigEntry<bool> BuildFromContainers;
        internal static ConfigEntry<float> CraftRange;

        internal static ConfigEntry<KeyboardShortcut> HarvestKey;
        internal static ConfigEntry<bool> HarvestPickables;
        internal static ConfigEntry<float> HarvestRange;
        internal static ConfigEntry<string> ExcludedPickables;
        internal static ConfigEntry<bool> IgnorePlayerPlacedPickables;
        internal static ConfigEntry<string> PatchKinds;
        internal static ConfigEntry<float> PatchRadius;
        internal static ConfigEntry<float> MagnetRange;
        internal static ConfigEntry<float> MagnetDuration;

        internal static ConfigEntry<KeyboardShortcut> SortKey;
        internal static ConfigEntry<bool> SortPlayerInventory;
        internal static ConfigEntry<bool> SortHotbar;
        internal static ConfigEntry<string> SortKeepInPlace;

        internal static ConfigEntry<KeyboardShortcut> SearchKey;
        internal static ConfigEntry<float> SearchRange;
        internal static ConfigEntry<float> SearchMarkSeconds;

        private Harmony _harmony;

        private void Awake()
        {
            DepositKey = Config.Bind("General", "DepositKey",
                new KeyboardShortcut(KeyCode.G, KeyCode.LeftAlt),
                "Key (or key combination) that stores your items in nearby containers. " +
                "Use a combination such as 'G + LeftAlt' so it does not clash with keys that already have an action.");
            Range = Config.Bind("General", "Range", 10f,
                new ConfigDescription("Maximum distance, in meters, to the containers that receive items.",
                    new AcceptableValueRange<float>(1f, 50f)));
            FillEmptySlots = Config.Bind("General", "FillEmptySlots", true,
                "If true, items may also go into empty slots of a container that already holds that item. " +
                "If false, only existing stacks are topped up.");
            IgnoreHotbar = Config.Bind("General", "IgnoreHotbar", true,
                "If true, items in the hotbar (first inventory row) are never stored.");
            IgnoreConsumables = Config.Bind("General", "IgnoreConsumables", true,
                "If true, food, meads and potions are never stored by the deposit key, wherever they are in your inventory.");
            OnlyPlayerBuiltContainers = Config.Bind("General", "OnlyPlayerBuiltContainers", true,
                "If true, only containers built by players are used (dungeon and world chests are ignored). " +
                "Applies to every feature of the mod.");
            IncludeCartsAndShips = Config.Bind("General", "IncludeCartsAndShips", false,
                "If true, the storage of carts and ships also counts as a nearby container. " +
                "Applies to every feature of the mod.");
            ExcludedItems = Config.Bind("General", "ExcludedItems", "",
                "Comma-separated prefab names of items that must never be stored, e.g. 'Coins,Resin'.");

            AutoStoreCookedFood = Config.Bind("CookedFood", "AutoStore", true,
                "If true, food that finishes cooking on a cooking station or in an oven is moved into a nearby " +
                "container right away, so it never burns.");
            CookedFoodRange = Config.Bind("CookedFood", "Range", 10f,
                new ConfigDescription("Maximum distance, in meters, from the cooking station or oven to the containers.",
                    new AcceptableValueRange<float>(1f, 50f)));
            CookedFoodAnyContainer = Config.Bind("CookedFood", "UseAnyContainer", true,
                "Containers that already hold that food are always used first. If true and none of them has room, " +
                "the food goes into any nearby container with a free slot. If false, it stays on the station.");

            CraftFromContainersEnabled = Config.Bind("CraftFromContainers", "Enabled", true,
                "If true, crafting stations (workbench, forge, cauldron, food preparation table...) also use " +
                "materials from nearby containers. Materials in your inventory are always used first.");
            BuildFromContainers = Config.Bind("CraftFromContainers", "UseForBuilding", true,
                "If true, building with the hammer (and other build tools) also uses materials from nearby containers, " +
                "within the same Range. Works even if Enabled is false. Materials in your inventory are always used first.");
            CraftRange = Config.Bind("CraftFromContainers", "Range", 20f,
                new ConfigDescription("Maximum distance, in meters, from you to the containers whose materials can be used.",
                    new AcceptableValueRange<float>(1f, 100f)));

            HarvestKey = Config.Bind("Harvest", "HarvestKey",
                new KeyboardShortcut(KeyCode.H, KeyCode.LeftAlt),
                "Key (or key combination) that harvests everything ready around you and turns on the item magnet.");
            HarvestPickables = Config.Bind("Harvest", "HarvestPickables", true,
                "If true, the key picks every ready crop, berry bush, mushroom, flint, branch... in range so its items " +
                "drop to the ground. If false, the key only turns on the magnet.");
            HarvestRange = Config.Bind("Harvest", "HarvestRange", 15f,
                new ConfigDescription("Maximum distance, in meters, to the things that are harvested.",
                    new AcceptableValueRange<float>(1f, 50f)));
            ExcludedPickables = Config.Bind("Harvest", "ExcludedPickables", "",
                "Comma-separated prefab names of pickables that must never be harvested, " +
                "e.g. 'Pickable_Stone,Pickable_Branch'.");
            IgnorePlayerPlacedPickables = Config.Bind("Harvest", "IgnorePlayerPlaced", true,
                "If true, the harvest key skips pickables a player placed by hand (dandelions, mushrooms, berry bushes... " +
                "planted as decoration with mods such as PlantEverything). Crops grown from seeds are still harvested.");
            PatchKinds = Config.Bind("Harvest", "PatchKinds", "berry,mushroom",
                "Comma-separated pieces of prefab names. Pickables a player placed by hand whose name contains one of " +
                "them (berry bushes, mushrooms...) ARE harvested when they are planted in a patch of several rows, and " +
                "left alone when they are on their own or in a single row (decoration). Other hand-placed pickables " +
                "are never harvested while IgnorePlayerPlaced is true.");
            PatchRadius = Config.Bind("Harvest", "PatchRadius", 3f,
                new ConfigDescription("Distance, in meters, within which plants count as neighbors when deciding whether " +
                    "they form a patch or a row. Raise it if your plants are planted far apart.",
                    new AcceptableValueRange<float>(1f, 10f)));
            MagnetRange = Config.Bind("Harvest", "MagnetRange", 20f,
                new ConfigDescription("While the magnet is on, items lying within this distance, in meters, fly to you " +
                                      "(as long as you can carry them).",
                    new AcceptableValueRange<float>(2f, 50f)));
            MagnetDuration = Config.Bind("Harvest", "MagnetDuration", 10f,
                new ConfigDescription("How long, in seconds, the magnet stays on.",
                    new AcceptableValueRange<float>(1f, 120f)));

            SortKey = Config.Bind("Sort", "SortKey",
                new KeyboardShortcut(KeyCode.O, KeyCode.LeftAlt),
                "Key (or key combination) that sorts the open container and your inventory: joins partial stacks and " +
                "orders the items by type and name.");
            SortPlayerInventory = Config.Bind("Sort", "SortPlayerInventory", true,
                "If true, the sort key also sorts your own inventory.");
            SortHotbar = Config.Bind("Sort", "SortHotbar", false,
                "If true, the hotbar (first row of your inventory) is sorted too. If false, it is left as it is.");

            SortKeepInPlace = Config.Bind("Sort", "KeepInPlace", "Equipment,Consumables",
                "Kinds of items that sorting never moves in YOUR inventory, so the layout you chose stays as it is. " +
                "The other items are sorted into the free slots around them. Comma-separated, any of: Equipment " +
                "(weapons, shields, tools, torches, armor, capes, belts...), Consumables (food, meads, potions), Ammo, " +
                "Materials, Fish, Trophies, Misc. Leave it empty to sort everything. Containers are always fully sorted.");
            SearchKey = Config.Bind("Search", "SearchKey",
                new KeyboardShortcut(KeyCode.B, KeyCode.LeftAlt),
                "Key (or key combination) that opens the search box. Type part of an item name (in the game's " +
                "language, accents optional) and the containers that hold it light up and are marked on the map.");
            SearchRange = Config.Bind("Search", "Range", 100f,
                new ConfigDescription("Maximum distance, in meters, to the containers that are searched. Only " +
                                      "containers loaded around you (roughly your whole base) can be searched.",
                    new AcceptableValueRange<float>(5f, 300f)));
            SearchMarkSeconds = Config.Bind("Search", "MarkSeconds", 60f,
                new ConfigDescription("How long, in seconds, the containers found stay lit and marked on the map.",
                    new AcceptableValueRange<float>(5f, 600f)));

            // Patch each feature on its own, so a game update that breaks one of them does not disable the others.
            _harmony = new Harmony(ModGuid);
            foreach (Type type in AccessTools.GetTypesFromAssembly(typeof(QuickDepositPlugin).Assembly))
            {
                try
                {
                    _harmony.CreateClassProcessor(type).Patch();
                }
                catch (Exception e)
                {
                    Logger.LogError($"Could not apply {type.FullName}, that feature is disabled: {e}");
                }
            }
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }

        private void Update()
        {
            if (DepositKey.Value.IsDown() && CanUseHotkey())
            {
                Depositor.DepositToNearbyContainers(Player.m_localPlayer);
            }

            if (HarvestKey.Value.IsDown() && CanUseHotkey())
            {
                Harvester.HarvestAndAttract(Player.m_localPlayer);
            }

            if (SortKey.Value.IsDown() && CanUseHotkey())
            {
                Sorter.SortOpenInventories(Player.m_localPlayer);
            }

            if (SearchKey.Value.IsDown() && CanUseHotkey())
            {
                ItemSearch.Ask();
            }

            Harvester.UpdateMagnet(Time.time);
            ItemSearch.UpdateMarks(Time.time);
        }

        /// <summary>Picks the message in the game's language (Spanish or English).</summary>
        internal static string Text(string spanish, string english)
        {
            return Localization.instance != null && Localization.instance.GetSelectedLanguage() == "Spanish"
                ? spanish
                : english;
        }

        /// <summary>The item's name as the player sees it, in the game's language.</summary>
        internal static string DisplayName(ItemDrop.ItemData item)
        {
            return Localization.instance != null ? Localization.instance.Localize(item.m_shared.m_name) : item.m_shared.m_name;
        }

        /// <summary>Parses a comma-separated list of prefab names from the config.</summary>
        internal static HashSet<string> ParseNames(string names)
        {
            return new HashSet<string>(
                names.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(name => name.Trim())
                    .Where(name => name.Length > 0),
                StringComparer.OrdinalIgnoreCase);
        }

        private static bool CanUseHotkey()
        {
            Player player = Player.m_localPlayer;
            if (player == null || player.IsDead() || player.InCutscene() || player.IsTeleporting())
            {
                return false;
            }

            // Ignore the key while the player is typing or a blocking menu is open.
            if (Chat.instance != null && Chat.instance.HasFocus())
            {
                return false;
            }

            return !global::Console.IsVisible() && !TextInput.IsVisible() && !Menu.IsVisible() &&
                   !Minimap.IsOpen() && !StoreGui.IsVisible();
        }
    }
}

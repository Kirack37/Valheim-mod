using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace VoltureTaming
{
    [BepInPlugin(ModGuid, ModName, ModVersion)]
    public class VoltureTamingPlugin : BaseUnityPlugin
    {
        public const string ModGuid = "kirack37.VoltureTaming";
        public const string ModName = "VoltureTaming";
        public const string ModVersion = "1.2.1";

        internal static ManualLogSource Log;

        internal static ConfigEntry<string> CreaturePrefab;
        internal static ConfigEntry<string> EggPrefab;

        internal static ConfigEntry<bool> HatchEggs;
        internal static ConfigEntry<float> HatchTime;
        internal static ConfigEntry<bool> HatchRequiresHeat;
        internal static ConfigEntry<bool> HatchTamed;

        internal static ConfigEntry<bool> TamingEnabled;
        internal static ConfigEntry<string> TamingFood;
        internal static ConfigEntry<float> TamingTime;
        internal static ConfigEntry<bool> Commandable;

        internal static ConfigEntry<bool> LayEggs;

        internal static ConfigEntry<bool> MooseEnabled;
        internal static ConfigEntry<string> MoosePrefab;
        internal static ConfigEntry<string> MooseCalfPrefab;
        internal static ConfigEntry<string> MooseFood;
        internal static ConfigEntry<float> MooseTamingTime;
        internal static ConfigEntry<bool> MooseCommandable;
        internal static ConfigEntry<bool> MooseBreeding;
        internal static ConfigEntry<float> MooseGrowTime;

        internal static ConfigEntry<bool> PortalFollowers;
        internal static ConfigEntry<float> PortalFollowRange;

        private Harmony _harmony;

        private void Awake()
        {
            Log = Logger;

            CreaturePrefab = Config.Bind("General", "CreaturePrefab", "Volture",
                "Prefab name of the volture. Only change it if a game update renames it.");
            EggPrefab = Config.Bind("General", "EggPrefab", "VoltureEgg",
                "Prefab name of the volture egg. Only change it if a game update renames it.");

            HatchEggs = Config.Bind("Eggs", "Hatch", true,
                "If true, a volture egg dropped on the ground next to a fire hatches into a volture.");
            HatchTime = Config.Bind("Eggs", "HatchTime", 1800f,
                new ConfigDescription("Seconds an egg must stay warm before it hatches (1800 = 30 minutes).",
                    new AcceptableValueRange<float>(10f, 86400f)));
            HatchRequiresHeat = Config.Bind("Eggs", "RequireHeat", true,
                "If true, the egg only incubates next to a fire (campfire, hearth, brazier...). If the heat goes " +
                "away, incubation starts over.");
            HatchTamed = Config.Bind("Eggs", "HatchTamed", true,
                "If true, the volture that hatches is already tamed.");

            TamingEnabled = Config.Bind("Taming", "Enabled", true,
                "If true, wild voltures can be tamed by feeding them, like wolves.");
            TamingFood = Config.Bind("Taming", "Food",
                "RawMeat,DeerMeat,NeckTail,WolfMeat,LoxMeat,SerpentMeat,BugMeat,HareMeat,ChickenMeat,AsksvinMeat,VoltureMeat",
                "Comma-separated prefab names of the items voltures eat. Names that do not exist are ignored.");
            TamingTime = Config.Bind("Taming", "TamingTime", 600f,
                new ConfigDescription("Seconds a fed, calm volture needs to become tamed.",
                    new AcceptableValueRange<float>(10f, 7200f)));
            Commandable = Config.Bind("Taming", "Commandable", true,
                "If true, you can tell a tamed volture to follow you or stay (use key on it).");

            LayEggs = Config.Bind("Breeding", "LayEggs", true,
                "If true, fed tamed voltures lay volture eggs, like hens. Needs [Taming] Enabled.");

            MooseEnabled = Config.Bind("Moose", "Enabled", true,
                "If true, the moose of the Deep North can be tamed by feeding it. Whatever the game already gives the " +
                "moose (taming, food, breeding, saddle) is kept; the mod only adds what is missing.");
            MoosePrefab = Config.Bind("Moose", "CreaturePrefab", "Moose",
                "Prefab name of the moose. Only change it if a game update renames it.");
            MooseCalfPrefab = Config.Bind("Moose", "CalfPrefab", "Moose_calf",
                "Prefab name of the moose calf. Only change it if a game update renames it.");
            MooseFood = Config.Bind("Moose", "Food",
                "Barley,Flax,Carrot,Turnip,Onion,Cloudberry,Blueberries,Raspberry,Mushroom,MushroomYellow,Fiddleheadfern",
                "Comma-separated prefab names of the items moose eat. Only used if the game gives the moose no food " +
                "of its own. Names that do not exist are ignored.");
            MooseTamingTime = Config.Bind("Moose", "TamingTime", 1800f,
                new ConfigDescription("Seconds a fed, calm moose needs to become tamed. Only used if the game does " +
                    "not make the moose tameable itself.", new AcceptableValueRange<float>(10f, 7200f)));
            MooseCommandable = Config.Bind("Moose", "Commandable", true,
                "If true, you can tell a tamed moose to follow you or stay (use key on it).");
            MooseBreeding = Config.Bind("Moose", "Breeding", true,
                "If true, two fed tamed moose close together have calves, and calves grow into tamed moose.");
            MooseGrowTime = Config.Bind("Moose", "GrowTime", 3000f,
                new ConfigDescription("Seconds a calf needs to grow into a moose (3000 = 50 minutes). Only used if " +
                    "the game does not make calves grow up itself.", new AcceptableValueRange<float>(10f, 86400f)));

            PortalFollowers = Config.Bind("Portals", "TamedFollowersTeleport", true,
                "If true, tamed creatures that are following you and are close when you go through a portal arrive " +
                "with you (moose, voltures, wolves, boars, lox... any tamed creature).");
            PortalFollowRange = Config.Bind("Portals", "Range", 15f,
                new ConfigDescription("Maximum distance, in meters, from you to the followers that come along.",
                    new AcceptableValueRange<float>(1f, 50f)));

            // Patch each feature on its own, so a game update that breaks one of them does not disable the others.
            _harmony = new Harmony(ModGuid);
            foreach (Type type in AccessTools.GetTypesFromAssembly(typeof(VoltureTamingPlugin).Assembly))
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

        internal static bool IsSpanish()
        {
            return Localization.instance != null && Localization.instance.GetSelectedLanguage() == "Spanish";
        }
    }
}

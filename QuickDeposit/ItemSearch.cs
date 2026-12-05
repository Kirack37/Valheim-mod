using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using HarmonyLib;
using UnityEngine;

namespace QuickDeposit
{
    /// <summary>
    /// Search key: asks what to look for, counts it in the containers around the player, lights those containers up
    /// and marks them on the map.
    /// </summary>
    internal class ItemSearch : TextReceiver
    {
        private const int MaxQueryLength = 40;
        private const int MaxNamesShown = 4;

        private static readonly ItemSearch Receiver = new ItemSearch();
        private static readonly List<Minimap.PinData> s_pins = new List<Minimap.PinData>();
        private static readonly List<GameObject> s_markers = new List<GameObject>();
        private static float s_marksEndTime;

        // Called through reflection because its optional parameters change between game versions.
        private static readonly MethodInfo AddPinMethod = AccessTools.GetDeclaredMethods(typeof(Minimap))
            .FirstOrDefault(method => method.Name == "AddPin" && method.ReturnType == typeof(Minimap.PinData));

        public static void Ask()
        {
            if (TextInput.instance != null)
            {
                TextInput.instance.RequestText(Receiver,
                    QuickDepositPlugin.Text("¿Qué buscas en los cofres?", "What are you looking for?"), MaxQueryLength);
            }
        }

        // Each search starts with an empty box, ready to type.
        public string GetText()
        {
            return "";
        }

        public void SetText(string text)
        {
            string query = (text ?? "").Trim();
            if (query.Length > 0 && Player.m_localPlayer != null)
            {
                Search(Player.m_localPlayer, query);
            }
        }

        public static void Search(Player player, string query)
        {
            ClearMarks();

            Vector3 center = player.transform.position;
            List<Found> found = Find(NearbyContainers.Find(center, QuickDepositPlugin.SearchRange.Value), query);
            if (found.Count == 0)
            {
                player.Message(MessageHud.MessageType.Center, string.Format(
                    QuickDepositPlugin.Text("No hay «{0}» en los cofres cercanos", "No '{0}' in nearby containers"), query));
                return;
            }

            float seconds = QuickDepositPlugin.SearchMarkSeconds.Value;
            s_marksEndTime = Time.time + seconds;
            foreach (Found result in found)
            {
                Mark(result, seconds);
            }

            player.Message(MessageHud.MessageType.Center, Summary(query, found, center));
        }

        /// <summary>Containers holding items whose name contains the query (ignoring case and accents), nearest first.</summary>
        internal static List<Found> Find(List<Container> containers, string query)
        {
            string needle = Normalize(query);
            var found = new List<Found>();
            foreach (Container container in containers)
            {
                var result = new Found { Container = container };
                foreach (ItemDrop.ItemData item in container.GetInventory().GetAllItems())
                {
                    string name = QuickDepositPlugin.DisplayName(item);
                    if (Matches(name, item.m_dropPrefab != null ? item.m_dropPrefab.name : null, needle))
                    {
                        result.Count += item.m_stack;
                        result.CountByName.TryGetValue(name, out int count);
                        result.CountByName[name] = count + item.m_stack;
                    }
                }

                if (result.Count > 0)
                {
                    found.Add(result);
                }
            }

            return found;
        }

        /// <summary>Whether the shown name or the internal name of an item contains the normalized query.</summary>
        internal static bool Matches(string name, string prefabName, string needle)
        {
            return Normalize(name).Contains(needle) || (prefabName != null && Normalize(prefabName).Contains(needle));
        }

        /// <summary>Lower case without accents, so "Hierro" finds "hierro" and "Tunica" finds "Túnica".</summary>
        internal static string Normalize(string text)
        {
            string decomposed = text.ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var result = new StringBuilder(decomposed.Length);
            foreach (char c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    result.Append(c);
                }
            }

            return result.ToString();
        }

        internal static void UpdateMarks(float now)
        {
            if (s_pins.Count > 0 && now >= s_marksEndTime)
            {
                ClearMarks();
            }
        }

        private static string Summary(string query, List<Found> found, Vector3 center)
        {
            var totals = new Dictionary<string, int>();
            foreach (Found result in found)
            {
                foreach (KeyValuePair<string, int> entry in result.CountByName)
                {
                    totals.TryGetValue(entry.Key, out int count);
                    totals[entry.Key] = count + entry.Value;
                }
            }

            int total = totals.Values.Sum();
            var lines = new List<string>
            {
                string.Format(QuickDepositPlugin.Text("{0}: {1} en {2} cofre(s)", "{0}: {1} in {2} container(s)"),
                    totals.Count == 1 ? totals.Keys.First() : query, total, found.Count),
            };

            if (totals.Count > 1)
            {
                IEnumerable<string> names = totals.OrderByDescending(entry => entry.Value)
                    .Take(MaxNamesShown)
                    .Select(entry => $"{entry.Key} {entry.Value}");
                lines.Add(string.Join(" · ", names) + (totals.Count > MaxNamesShown ? " · …" : ""));
            }

            Found nearest = found.OrderBy(result => Vector3.Distance(center, result.Container.transform.position)).First();
            Vector3 position = nearest.Container.transform.position;
            lines.Add(string.Format(
                QuickDepositPlugin.Text("El más cercano: {0} a {1} m ({2}). Marcados en el mapa.",
                    "Nearest: {0} at {1} m ({2}). Marked on the map."),
                nearest.Count, Mathf.RoundToInt(Vector3.Distance(center, position)), Direction(center, position)));
            return string.Join("\n", lines);
        }

        private static string Direction(Vector3 from, Vector3 to)
        {
            float dx = to.x - from.x;
            float dz = to.z - from.z;
            if (dx * dx + dz * dz < 4f)
            {
                return QuickDepositPlugin.Text("aquí mismo", "right here");
            }

            // North is +z on the map.
            float angle = Mathf.Atan2(dx, dz) * Mathf.Rad2Deg;
            int index = Mathf.RoundToInt((angle + 360f) % 360f / 45f) % 8;
            string[] spanish = { "norte", "noreste", "este", "sureste", "sur", "suroeste", "oeste", "noroeste" };
            string[] english = { "north", "northeast", "east", "southeast", "south", "southwest", "west", "northwest" };
            return QuickDepositPlugin.Text(spanish[index], english[index]);
        }

        private static void Mark(Found result, float seconds)
        {
            Container container = result.Container;
            var marker = new GameObject("QuickDeposit_SearchMarker");
            marker.transform.SetParent(container.transform, false);
            marker.transform.position = container.transform.position + Vector3.up * 1.5f;
            marker.AddComponent<SearchMarker>().Init(container.GetComponentInParent<WearNTear>(), seconds);
            s_markers.Add(marker);

            string label = result.CountByName.Count == 1
                ? $"{result.CountByName.Keys.First()} {result.Count}"
                : $"{result.Count}";
            AddPin(container.transform.position, label);
        }

        private static void AddPin(Vector3 position, string label)
        {
            if (Minimap.instance == null || AddPinMethod == null)
            {
                return;
            }

            ParameterInfo[] parameters = AddPinMethod.GetParameters();
            var args = new object[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                Type type = parameters[i].ParameterType;
                if (type == typeof(Vector3))
                {
                    args[i] = position;
                }
                else if (type == typeof(Minimap.PinType))
                {
                    args[i] = Minimap.PinType.Icon3;
                }
                else if (type == typeof(string))
                {
                    args[i] = label;
                }
                else if (type == typeof(bool))
                {
                    // Not saved with the map, not crossed out.
                    args[i] = false;
                }
                else
                {
                    object value = parameters[i].HasDefaultValue ? parameters[i].DefaultValue : null;
                    args[i] = value == null && type.IsValueType ? Activator.CreateInstance(type) : value;
                }
            }

            if (AddPinMethod.Invoke(Minimap.instance, args) is Minimap.PinData pin)
            {
                s_pins.Add(pin);
            }
        }

        private static void ClearMarks()
        {
            if (Minimap.instance != null)
            {
                foreach (Minimap.PinData pin in s_pins)
                {
                    Minimap.instance.RemovePin(pin);
                }
            }

            s_pins.Clear();

            foreach (GameObject marker in s_markers)
            {
                if (marker != null)
                {
                    UnityEngine.Object.Destroy(marker);
                }
            }

            s_markers.Clear();
        }

        internal class Found
        {
            public Container Container;
            public int Count;
            public readonly Dictionary<string, int> CountByName = new Dictionary<string, int>();
        }
    }

    /// <summary>Lights up a container found by a search for a while.</summary>
    internal class SearchMarker : MonoBehaviour
    {
        private const float HighlightInterval = 0.1f;

        private Light m_light;
        private WearNTear m_piece;
        private float m_endTime;
        private float m_nextHighlight;

        public void Init(WearNTear piece, float seconds)
        {
            m_piece = piece;
            m_endTime = Time.time + seconds;

            m_light = gameObject.AddComponent<Light>();
            m_light.type = LightType.Point;
            m_light.color = new Color(1f, 0.85f, 0.3f);
            m_light.range = 5f;
            m_light.shadows = LightShadows.None;
        }

        private void Update()
        {
            if (Time.time >= m_endTime)
            {
                Destroy(gameObject);
                return;
            }

            m_light.intensity = 1.5f + Mathf.PingPong(Time.time * 4f, 2.5f);

            // The same glow as hovering a piece with the hammer; it fades by itself shortly after the last call.
            if (m_piece != null && Time.time >= m_nextHighlight)
            {
                m_nextHighlight = Time.time + HighlightInterval;
                m_piece.Highlight();
            }
        }
    }
}

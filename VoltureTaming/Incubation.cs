using System;

namespace VoltureTaming
{
    /// <summary>
    /// Incubation rules of a volture egg, the same as for chicken eggs: a single egg (not a stack) lying next to a
    /// fire incubates, and it hatches once it has stayed warm for the whole hatch time. Times are world seconds.
    /// </summary>
    internal static class Incubation
    {
        public static bool CanIncubate(int stack, bool warm, bool requireHeat)
        {
            return stack == 1 && (warm || !requireHeat);
        }

        /// <summary>When incubation started (0 = not incubating). Losing the heat starts it over.</summary>
        public static float NextStart(float start, bool canIncubate, double now)
        {
            if (!canIncubate)
            {
                return 0f;
            }

            return start > 0f ? start : (float)now;
        }

        public static bool IsReady(float start, double now, float hatchTime)
        {
            return start > 0f && now >= start + hatchTime;
        }

        public static string Describe(float start, int stack, bool warm, bool requireHeat, double now, float hatchTime,
            bool spanish)
        {
            if (stack > 1)
            {
                return spanish ? "Suelta los huevos de uno en uno para incubarlos" : "Drop the eggs one at a time to incubate them";
            }

            if (start > 0f)
            {
                int minutes = Math.Max(1, (int)Math.Ceiling((start + hatchTime - now) / 60.0));
                return spanish ? $"Incubando: eclosiona en {minutes} min" : $"Incubating: hatches in {minutes} min";
            }

            if (requireHeat && !warm)
            {
                return spanish ? "Necesita calor: déjalo junto a un fuego" : "Needs heat: leave it next to a fire";
            }

            return spanish ? "Empezará a incubarse en unos segundos" : "Will start incubating in a few seconds";
        }
    }
}

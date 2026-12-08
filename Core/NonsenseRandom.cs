using System;
using System.Collections.Generic;

namespace KerbalNonsense.Core
{
    /// <summary>
    /// All randomness goes through one place. KSP calls this from the main thread only,
    /// so no locking is required.
    /// </summary>
    internal static class NonsenseRandom
    {
        private static readonly Random Rng = new Random();

        public static double Value()
        {
            return Rng.NextDouble();
        }

        public static bool Chance(double probability)
        {
            if (probability <= 0.0)
            {
                return false;
            }

            if (probability >= 1.0)
            {
                return true;
            }

            return Rng.NextDouble() < probability;
        }

        public static double Range(double minimum, double maximum)
        {
            if (maximum <= minimum)
            {
                return minimum;
            }

            return minimum + Rng.NextDouble() * (maximum - minimum);
        }

        public static float Range(float minimum, float maximum)
        {
            return (float)Range((double)minimum, (double)maximum);
        }

        public static int Range(int minimumInclusive, int maximumExclusive)
        {
            if (maximumExclusive <= minimumInclusive)
            {
                return minimumInclusive;
            }

            return Rng.Next(minimumInclusive, maximumExclusive);
        }

        public static T Pick<T>(IList<T> items)
        {
            if (items == null || items.Count == 0)
            {
                return default(T);
            }

            return items[Rng.Next(items.Count)];
        }
    }
}

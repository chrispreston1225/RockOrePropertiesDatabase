using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace RockOrePropertiesDatabase
{
    internal static class StartupOreSearchBootstrap
    {
        public static void RunBeforeMainForm()
        {
            using (var dialog = new StartupOreSearchDialog())
            {
                dialog.ShowDialog();
            }
        }
    }

    internal static class StartupOreSearchCache
    {
        private static readonly object SyncRoot = new object();
        private static List<RockPropertyData> prefetchedRockProperties = new List<RockPropertyData>();

        public static bool HasPrefetchedRockProperties
        {
            get
            {
                lock (SyncRoot)
                {
                    return prefetchedRockProperties.Count > 0;
                }
            }
        }

        public static void SetPrefetchedRockProperties(IEnumerable<RockPropertyData> rocks)
        {
            lock (SyncRoot)
            {
                prefetchedRockProperties = (rocks ?? Enumerable.Empty<RockPropertyData>())
                    .Where(rock => rock != null && !string.IsNullOrWhiteSpace(rock.RockName))
                    .Select(CloneRockProperty)
                    .Where(rock => rock != null && !string.IsNullOrWhiteSpace(rock.RockName))
                    .GroupBy(rock => rock.RockName.Trim(), StringComparer.OrdinalIgnoreCase)
                    .Select(group => group.First())
                    .ToList();
            }
        }

        public static void MergeInto(RockPropertiesDatabase database)
        {
            if (database == null)
                return;

            List<RockPropertyData> snapshot;
            lock (SyncRoot)
            {
                snapshot = prefetchedRockProperties
                    .Select(CloneRockProperty)
                    .ToList();
            }

            foreach (RockPropertyData rock in snapshot)
            {
                database.UpsertRockProperty(rock);
            }
        }

        internal static RockPropertyData CloneRockProperty(RockPropertyData rock)
        {
            if (rock == null)
                return null;

            string sanitizedRockName = RockNameSanitizer.SanitizeRockOrMineralText(rock.RockName);
            if (string.IsNullOrWhiteSpace(sanitizedRockName))
                return null;

            return new RockPropertyData
            {
                RockName = sanitizedRockName,
                Alias = rock.Alias,
                RockType = RockNameSanitizer.SanitizeRockOrMineralText(rock.RockType),
                Category = rock.Category,
                PWaveVelocity = CloneRange(rock.PWaveVelocity),
                SWaveVelocity = CloneRange(rock.SWaveVelocity),
                Density = CloneRange(rock.Density),
                StaticTensile = CloneRange(rock.StaticTensile),
                StaticCompressive = CloneRange(rock.StaticCompressive),
                DynamicTensile = CloneRange(rock.DynamicTensile),
                DynamicCompressive = CloneRange(rock.DynamicCompressive),
                RMR = CloneRange(rock.RMR),
                RQD = CloneRange(rock.RQD),
                JRC = CloneRange(rock.JRC),
                KIntercept = CloneRange(rock.KIntercept),
                MSlope = CloneRange(rock.MSlope)
            };
        }

        private static Range CloneRange(Range range)
        {
            if (range == null)
                return null;

            return new Range
            {
                Min = range.Min,
                Typical = range.Typical,
                Max = range.Max
            };
        }
    }

    }

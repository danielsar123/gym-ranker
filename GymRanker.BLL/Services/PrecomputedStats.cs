// BLL/Services/PrecomputedStats.cs
using System.Collections.Concurrent;
using System.Text.Json;
// Reuse the exact namespaces/types from your DataGenerator models:
using GymRanker.Presentation.Models; // or whatever namespace you’re using for the POCOs
// Types expected:
//   PrecomputedAgeClass, GlobalMetrics, SexNode, WeightClassMetrics, TestGroupMetrics,
//   EquipmentMetrics, MetricCurve

namespace GymCalculator.BLL.Services
{
    public sealed class PrecomputedStats
    {
        private readonly string _baseDir;
        private readonly string _filePattern;
        private readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

        // lazy cache: AgeClass → PrecomputedAgeClass
        private readonly ConcurrentDictionary<string, PrecomputedAgeClass> _cache = new();

        public PrecomputedStats(string baseDir, string filePattern)
        {
            _baseDir = baseDir;
            _filePattern = filePattern;
        }

        // ---------- Global metrics (Wilks/Dots) ----------
        public double GetGlobalPercentile(string ageClass, string sex, string metric /* "Wilks"|"Dots" */, double value)
        {
            var model = Load(ageClass);

            var s = NormalizeSex(sex); // "M" or "F"
            if (model.Global is null || !model.Global.TryGetValue(s, out var g) || g is null)
                return 0.0;

            MetricCurve? series =
                metric.Equals("Wilks", StringComparison.OrdinalIgnoreCase) ? g.Wilks :
                metric.Equals("Dots", StringComparison.OrdinalIgnoreCase) ? g.Dots : null;

            return PercentileFromSeries(series, value);
        }

        // ---------- Specific lift (Bench/Squat/Deadlift) ----------
        // tested: "Tested" | "Untested" | "Any"
        // equipment: "all" | "raw" | "single-ply" | "multi-ply" | "Any"
        public double GetLiftPercentile(
            string ageClass, string sex, string weightClassDisplay,
            string tested, string equipment, string lift /* "Bench"|"Squat"|"Deadlift" */,
            double value)
        {
            var model = Load(ageClass);

            var s = NormalizeSex(sex);                 // "M" or "F"
            var wcKey = ToJsonWcKey(weightClassDisplay); // "93kg"->"93", "120+kg"->"120+"

            if (model.Sex is null || !model.Sex.TryGetValue(s, out var sexNode) || sexNode?.WeightClasses is null)
                return 0.0;
            if (!sexNode.WeightClasses.TryGetValue(wcKey, out var wcNode) || wcNode is null)
                return 0.0;

            foreach (var tg in OrderedTestGroups(tested))
            {
                var testNode = tg == "Tested" ? wcNode.Tested : tg == "Untested" ? wcNode.Untested : null;
                if (testNode?.Equipment is null) continue;

                var ek = ResolveEquipmentKey(testNode.Equipment, equipment);
                if (ek is null) continue;

                var leaf = testNode.Equipment[ek];

                MetricCurve? series = lift switch
                {
                    "Bench" => leaf.Bench,
                    "Squat" => leaf.Squat,
                    "Deadlift" => leaf.Deadlift,
                    _ => null
                };

                // Use ECDF directly: floor(BinarySearch(values, x)) -> pcts[idx]
                var pct = PercentileFromSeries(series, value);
                // Return as soon as we found an applicable series (don’t “combine” Any)
                if (HasPoints(series)) return pct;
            }

            return 0.0;
        }
        // GLOBAL (Wilks/Dots) — returns percentile + (Values,Pcts) + Count in one go
        public PercentileSeriesResult ComputeGlobal(
            string ageClass, string sex, string metric, double value)
        {
            var model = Load(ageClass); // cached
            var s = NormalizeSex(sex);

            var result = new PercentileSeriesResult { Percentile = 0.0, Values = null, Pcts = null, SampleCount = 0 };

            if (model.Global == null || !model.Global.TryGetValue(s, out var g) || g == null)
                return result;

            var series = metric.Equals("Wilks", StringComparison.OrdinalIgnoreCase) ? g.Wilks
                      : metric.Equals("Dots", StringComparison.OrdinalIgnoreCase) ? g.Dots
                      : null;

            var pct = PercentileFromSeries(series, value);
            result = new PercentileSeriesResult
            {
                Percentile = pct,
                Values = series?.Values,
                Pcts = series?.Pcts,
                SampleCount = g.Count // authoritative count at Global level
            };
            return result;
        }

        // SPECIFIC (Bench/Squat/Deadlift) — single-shot percentile + series + Count
        public PercentileSeriesResult ComputeLift(
            string ageClass, string sex, string wcDisplayKg,
            string tested, string equipment, string lift, double value)
        {
            var model = Load(ageClass); // cached
            var s = NormalizeSex(sex);
            var wcKey = ToJsonWcKey(wcDisplayKg);

            var result = new PercentileSeriesResult { Percentile = 0.0, Values = null, Pcts = null, SampleCount = 0 };

            if (model.Sex == null || !model.Sex.TryGetValue(s, out var sexNode) || sexNode?.WeightClasses == null)
                return result;
            if (!sexNode.WeightClasses.TryGetValue(wcKey, out var wcNode) || wcNode == null)
                return result;

            foreach (var tg in OrderedTestGroups(tested))
            {
                var testNode = tg.Equals("Tested", StringComparison.OrdinalIgnoreCase) ? wcNode.Tested
                            : tg.Equals("Untested", StringComparison.OrdinalIgnoreCase) ? wcNode.Untested
                            : null;
                if (testNode?.Equipment == null) continue;
                if (equipment == "Any") equipment = "all";
                // If your Equipment dict is case-insensitive, this is a straight lookup:
                if (!testNode.Equipment.TryGetValue(equipment, out var equipNode) || equipNode == null) continue;

                var series = lift switch
                {
                    "Bench" => equipNode.Bench,
                    "Squat" => equipNode.Squat,
                    "Deadlift" => equipNode.Deadlift,
                    _ => null
                };

                var pct = PercentileFromSeries(series, value);
                return new PercentileSeriesResult
                {
                    Percentile = pct,
                    Values = series?.Values,
                    Pcts = series?.Pcts,
                    SampleCount = equipNode.Count // authoritative Count under the equipment category
                };
            }

            return result;
        }
        // Expose the exact MetricCurve for the selected series:

        public (double[] values, double[] pcts)? GetGlobalSeries(string ageClass, string sex, string metric)
        {
            var model = Load(ageClass);
            var s = NormalizeSex(sex);

            if (model.Global == null || !model.Global.TryGetValue(s, out var g) || g == null)
                return null;

            MetricCurve? series = metric.Equals("Wilks", StringComparison.OrdinalIgnoreCase) ? g.Wilks
                                 : metric.Equals("Dots", StringComparison.OrdinalIgnoreCase) ? g.Dots
                                 : null;

            if (series?.Values is double[] v && series.Pcts is double[] p && v.Length > 0 && p.Length > 0)
                return (v, p);

            return null;
        }

        public (double[] values, double[] pcts)? GetLiftSeries(
     string ageClass, string sex, string weightClassDisplay, string tested, string equipment, string lift)
        {
            var model = Load(ageClass);
            var s = NormalizeSex(sex);
            var wcKey = ToJsonWcKey(weightClassDisplay);

            if (model.Sex == null || !model.Sex.TryGetValue(s, out var sexNode) || sexNode?.WeightClasses == null)
                return null;
            if (!sexNode.WeightClasses.TryGetValue(wcKey, out var wcNode) || wcNode == null)
                return null;

            foreach (var tg in OrderedTestGroups(tested))
            {
                var testNode = tg == "Tested" ? wcNode.Tested : tg == "Untested" ? wcNode.Untested : null;
                if (testNode?.Equipment == null) continue;

                var ek = ResolveEquipmentKey(testNode.Equipment, equipment);
                if (ek == null) continue;

                if (!testNode.Equipment.TryGetValue(ek, out var leaf) || leaf == null) continue;

                MetricCurve? series = lift switch
                {
                    "Bench" => leaf.Bench,
                    "Squat" => leaf.Squat,
                    "Deadlift" => leaf.Deadlift,
                    _ => null
                };

                if (series?.Values is double[] v && series.Pcts is double[] p && v.Length > 0 && p.Length > 0)
                    return (v, p);
            }

            return null;
        }




        // ---------- Internals ----------

        private PrecomputedAgeClass Load(string ageClass)
        {
            return _cache.GetOrAdd(ageClass, ac =>
            {
                var normalized = ac.Replace("-", "_"); // "23-34" -> "23_34"
                var fileName = _filePattern.Replace("{ageClass}", normalized);
                var path = Path.Combine(_baseDir, fileName);

                if (!File.Exists(path))
                    throw new FileNotFoundException($"Precomputed file not found for AgeClass '{ac}': {path}");

                var bytes = File.ReadAllBytes(path);
                var model = JsonSerializer.Deserialize<PrecomputedAgeClass>(bytes, _json);
                if (model is null)
                    throw new InvalidOperationException($"Failed to deserialize: {path}");

                return model;
            });
        }

        private static string NormalizeSex(string? sex)
            => string.Equals(sex, "F", StringComparison.OrdinalIgnoreCase) ? "F" : "M";

        private static string ToJsonWcKey(string display /* "93kg" | "120+kg" */)
        {
            var t = display.Trim().ToLowerInvariant();
            return t.EndsWith("kg")
                ? t[..^2]            // remove "kg" -> "93" or "120+"
                : t;
        }

        private static IEnumerable<string> OrderedTestGroups(string tested)
        {
            if (string.Equals(tested, "Tested", StringComparison.OrdinalIgnoreCase)) return new[] { "Tested" };
            if (string.Equals(tested, "Untested", StringComparison.OrdinalIgnoreCase)) return new[] { "Untested" };
            // Any: prefer Tested first, then Untested
            return new[] { "Tested", "Untested" };
        }

        private static string? ResolveEquipmentKey(Dictionary<string, EquipmentMetrics> eqMap, string equipmentChoice)
        {
            if (!string.IsNullOrWhiteSpace(equipmentChoice) && !equipmentChoice.Equals("Any", StringComparison.OrdinalIgnoreCase))
                return eqMap.ContainsKey(equipmentChoice) ? equipmentChoice : null;

            // “Any”: prefer "all", then sensible fallbacks
            if (eqMap.ContainsKey("all")) return "all";
            if (eqMap.ContainsKey("raw")) return "raw";
            if (eqMap.ContainsKey("single-ply")) return "single-ply";
            if (eqMap.ContainsKey("multi-ply")) return "multi-ply";
            return eqMap.Keys.FirstOrDefault();
        }

        private static bool HasPoints(MetricCurve? s)
            => s?.Values is { Length: > 0 } && s.Pcts is { Length: > 0 };

        /// <summary>
        /// Uses your precomputed ECDF (inclusive): floor index from BinarySearch(Values, x) → Pcts[idx].
        /// Clamps below min to 0, above max to last pctl.
        /// </summary>
        private static double PercentileFromSeries(MetricCurve? series, double x)
        {
            if (series?.Values is null || series.Pcts is null) return 0.0;
            var vals = series.Values;
            var pcts = series.Pcts;
            var n = Math.Min(vals.Length, pcts.Length);
            if (n == 0) return 0.0;

            // If lengths differ for any reason, operate on the common prefix.
            int idx = Array.BinarySearch(vals, 0, n, x);
            if (idx < 0) idx = ~idx - 1;   // floor
            if (idx < 0) return 0.0;       // below min
            if (idx >= n) idx = n - 1;     // above max

            return pcts[idx];
        }
    }
}

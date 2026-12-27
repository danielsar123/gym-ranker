using System.Collections.Concurrent;
using System.Text.Json;
using System.Security.Cryptography;
using GymRanker.BLL.Models;

namespace GymCalculator.BLL.Services
{
    public sealed class PrecomputedStats
    {
        private readonly string _baseDir;
        private readonly string _filePattern;
        private readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

        private readonly ConcurrentDictionary<string, PrecomputedAgeClass> _cache = new();
        public DatasetManifest? Manifest { get; }

        public PrecomputedStats(string baseDir, string filePattern)
        {
            _baseDir = baseDir;
            _filePattern = filePattern;

            var manifestPath = Path.Combine(_baseDir, DatasetManifest.FileName);
            if (File.Exists(manifestPath))
            {
                Manifest = JsonSerializer.Deserialize<DatasetManifest>(File.ReadAllBytes(manifestPath), _json)
                    ?? throw new InvalidDataException("Dataset manifest is empty.");

                if (Manifest.ManifestVersion != 1 || Manifest.ArtifactSha256.Count == 0)
                    throw new InvalidDataException("Dataset manifest version or artifact list is invalid.");
            }
        }

        // ============================
        // GLOBAL (Wilks / Dots)
        // ============================

        public double GetGlobalPercentile(string ageClass, string sex, string metric, double value)
        {
            var model = Load(ageClass);
            var s = NormalizeSex(sex);

            if (model.Global == null || !model.Global.TryGetValue(s, out var g) || g == null)
                return 0.0;

            var series = SelectGlobalMetric(g, metric);
            return PercentileFromSeries(series, value);
        }

        public PercentileSeriesResult ComputeGlobal(string ageClass, string sex, string metric, double value)
        {
            var model = Load(ageClass);
            var s = NormalizeSex(sex);

            if (model.Global == null || !model.Global.TryGetValue(s, out var g) || g == null)
                return EmptyResult();

            var series = SelectGlobalMetric(g, metric);
            var pct = PercentileFromSeries(series, value);

            return new PercentileSeriesResult
            {
                Percentile = pct,
                Values = series?.Values,
                Pcts = series?.Pcts,
                SampleCount = series?.Count ?? 0
            };
        }

        public (double[] values, double[] pcts)? GetGlobalSeries(string ageClass, string sex, string metric)
        {
            var model = Load(ageClass);
            var s = NormalizeSex(sex);

            if (model.Global == null || !model.Global.TryGetValue(s, out var g) || g == null)
                return null;

            var series = SelectGlobalMetric(g, metric);

            if (HasPoints(series))
                return (series!.Values!, series.Pcts!);

            return null;
        }

        private static MetricCurve? SelectGlobalMetric(GlobalMetrics g, string metric)
        {
            if (metric.Equals("Wilks", StringComparison.OrdinalIgnoreCase))
                return g.Wilks;

            if (metric.Equals("Dots", StringComparison.OrdinalIgnoreCase))
                return g.Dots;

            return null;
        }

        // ============================
        // SPECIFIC LIFTS
        // ============================

        public double GetLiftPercentile(
            string ageClass,
            string sex,
            string weightClassDisplay,
            string tested,
            string equipment,
            string lift,
            double value)
        {
            var series = ResolveLiftSeries(ageClass, sex, weightClassDisplay, tested, equipment, lift);
            return PercentileFromSeries(series, value);
        }

        public PercentileSeriesResult ComputeLift(
            string ageClass,
            string sex,
            string wcDisplayKg,
            string tested,
            string equipment,
            string lift,
            double value)
        {
            var series = ResolveLiftSeries(ageClass, sex, wcDisplayKg, tested, equipment, lift);
            var pct = PercentileFromSeries(series, value);

            return new PercentileSeriesResult
            {
                Percentile = pct,
                Values = series?.Values,
                Pcts = series?.Pcts,
                SampleCount = series?.Count ?? 0
            };
        }

        public (double[] values, double[] pcts)? GetLiftSeries(
            string ageClass,
            string sex,
            string weightClassDisplay,
            string tested,
            string equipment,
            string lift)
        {
            var series = ResolveLiftSeries(ageClass, sex, weightClassDisplay, tested, equipment, lift);

            if (HasPoints(series))
                return (series!.Values!, series.Pcts!);

            return null;
        }

        // Centralized lift resolution (no duplication)
        private MetricCurve? ResolveLiftSeries(
            string ageClass,
            string sex,
            string weightClassDisplay,
            string tested,
            string equipment,
            string lift)
        {
            var model = Load(ageClass);
            var s = NormalizeSex(sex);
            var wcKey = ToJsonWcKey(weightClassDisplay);

            if (model.Sex == null ||
                !model.Sex.TryGetValue(s, out var sexNode) ||
                sexNode?.WeightClasses == null)
                return null;

            if (!sexNode.WeightClasses.TryGetValue(wcKey, out var wcNode) || wcNode == null)
                return null;

            var testNode = tested.Equals("Tested", StringComparison.OrdinalIgnoreCase)
                ? wcNode.Tested
                : wcNode.Untested;

            if (testNode?.Equipment == null)
                return null;

            var ek = ResolveEquipmentKey(testNode.Equipment, equipment);
            if (ek == null)
                return null;

            var equipNode = testNode.Equipment[ek];

            return lift switch
            {
                "Bench" => equipNode.Bench,
                "Squat" => equipNode.Squat,
                "Deadlift" => equipNode.Deadlift,
                _ => null
            };
        }

        // ============================
        // INTERNAL HELPERS
        // ============================

        private PrecomputedAgeClass Load(string ageClass)
        {
            return _cache.GetOrAdd(ageClass, ac =>
            {
                var normalized = ac.Replace("-", "_");
                var fileName = _filePattern.Replace("{ageClass}", normalized);
                var path = Path.Combine(_baseDir, fileName);

                if (!File.Exists(path))
                    throw new FileNotFoundException($"Precomputed file not found: {path}");

                var bytes = File.ReadAllBytes(path);
                if (Manifest != null &&
                    (!Manifest.ArtifactSha256.TryGetValue(Path.GetFileName(path), out var expectedHash) ||
                     !string.Equals(Convert.ToHexString(SHA256.HashData(bytes)), expectedHash, StringComparison.OrdinalIgnoreCase)))
                {
                    throw new InvalidDataException($"Precomputed file does not match dataset manifest: {fileName}");
                }

                var model = JsonSerializer.Deserialize<PrecomputedAgeClass>(bytes, _json);

                if (model == null)
                    throw new InvalidOperationException($"Failed to deserialize: {path}");

                return model;
            });
        }

        private static string NormalizeSex(string? sex)
            => string.Equals(sex, "F", StringComparison.OrdinalIgnoreCase) ? "F" : "M";

        private static string ToJsonWcKey(string display)
        {
            var t = display.Trim().ToLowerInvariant();
            return t.EndsWith("kg") ? t[..^2] : t;
        }

        private static string? ResolveEquipmentKey(
            Dictionary<string, EquipmentMetrics> eqMap,
            string equipmentChoice)
        {
            if (string.IsNullOrWhiteSpace(equipmentChoice))
                return null;

            return eqMap.Keys
                .FirstOrDefault(k => k.Equals(equipmentChoice, StringComparison.OrdinalIgnoreCase));
        }

        private static bool HasPoints(MetricCurve? s)
            => s?.Values is { Length: > 0 } && s.Pcts is { Length: > 0 };

        private static PercentileSeriesResult EmptyResult()
            => new() { Percentile = 0.0, Values = null, Pcts = null, SampleCount = 0 };

        private static double PercentileFromSeries(MetricCurve? series, double x)
        {
            if (series?.Values == null || series.Pcts == null)
                return 0.0;

            var vals = series.Values;
            var pcts = series.Pcts;
            var n = Math.Min(vals.Length, pcts.Length);

            if (n == 0)
                return 0.0;

            int idx = Array.BinarySearch(vals, 0, n, x);
            if (idx < 0) idx = ~idx - 1;
            if (idx < 0) return 0.0;
            if (idx >= n) idx = n - 1;

            return pcts[idx];
        }
    }
}

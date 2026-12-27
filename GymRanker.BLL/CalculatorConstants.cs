using System.Globalization;

namespace GymRanker.BLL;

/// <summary>Shared calculator rules, reference names and public paths used by Gym Ranker.</summary>
public static class CalculatorConstants
{
    public const string Kilograms = "kg";
    public const string Pounds = "lb";
    public const string UnitPattern = Kilograms + "|" + Pounds;
    public const string SexPattern = "M|F";

    // Keep the competition snapshot's conversion distinct from the NHANES conversion.
    public const decimal LbPerKg = 2.20462m;
    public const decimal GripKgPerLb = 0.45359237m;

    // Decimal RangeAttribute limits must be compile-time strings.
    public const int MinAge = 8;
    public const int MaxAge = 100;
    public const string MinScore = "40";
    public const string MaxScore = "900";
    public const string MinBodyweight = "30";
    public const string MaxBodyweight = "700";
    public const string MinLift = "20";
    public const string MaxLift = "1200";
    public const string GlobalMetricPattern = "Wilks|Dots";
    public const string LiftPattern = "Bench|Squat|Deadlift";
    public const string TestedPattern = "Tested|Untested";
    public const string EquipmentPattern = "All|Raw|Single-ply|Multi-ply";

    // Competition targets round up to reach the selected percentile.
    public const int MinimumSampleCount = 30;
    public const int MaxPercentile = 100;
    public const decimal TargetStepKg = 2.5m;
    public const decimal TargetStepLb = 5m;
    public const decimal MinimumTargetGap = 0.01m;
    public static decimal UnitsPerKg(string? unit) => unit == Pounds ? LbPerKg : 1m;
    public static decimal TargetStep(string? unit) => unit == Pounds ? TargetStepLb : TargetStepKg;

    // Brzycki (1993). Only estimated singles round to half units.
    public const int MinSetReps = 1;
    public const int MaxSetReps = 10;
    public const decimal BrzyckiSlope = 0.0278m;
    public const decimal BrzyckiIntercept = 1m + BrzyckiSlope;
    public const decimal OneRepStep = 0.5m;
    public const decimal SetWeightStep = 0.01m;
    public const decimal MinSetWeight = SetWeightStep;
    public const int MaxSetWeight = 2500;
    public static readonly int SetWeightDecimals = SetWeightStep.Scale;
    public static readonly int SetWeightMaxLength =
        MaxSetWeight.ToString(CultureInfo.InvariantCulture).Length + 1 + SetWeightDecimals;

    // Grip readings are per hand in the selected unit.
    public const string MinGrip = "0.1";
    public const string MaxGrip = "999";
    internal static readonly decimal MinGripValue = decimal.Parse(MinGrip, CultureInfo.InvariantCulture);
    internal static readonly decimal MaxGripValue = decimal.Parse(MaxGrip, CultureInfo.InvariantCulture);

    // A zero repetition count is distinct from an unreported event.
    public const int MinEventReps = 0;
    public const int MaxEventReps = 999;
    public const int MilitaryInputLength = 8;
    public const decimal MinMilitarySeconds = 0.1m;
    public const decimal MilitarySecondsStep = 0.1m;
    public const decimal MaxMilitaryMeasurement = 999.99m;

    // Approved local artifacts. Manifest entries never supply paths.
    public const string ManifestFileName = "dataset-manifest.json";
    public const string DefaultPercentilePattern = "precomputed_{ageClass}.json";
    internal const string GripFile = "grip-v1.json";
    internal const string MilitaryFile = "military-v1.json";
    internal const string MarineFile = "usmc-v1.json";
    internal const string RecruitFile = "norwegian-recruits-v1.json";

    // Fixed origin for canonical links and redirects, independent of the request host.
    private const string SiteHost = "rankmylift.com";
    public const string WwwHost = "www." + SiteHost;
    public const string SiteOrigin = "https://" + SiteHost;
    public const string BenchPath = "/bench-press-percentile-calculator";
    public const string SquatPath = "/squat-percentile-calculator";
    public const string DeadliftPath = "/deadlift-percentile-calculator";
    public const string RepMaxPath = "/one-rep-max-calculator";
    public const string GripPath = "/grip-strength";
    public const string MilitaryPath = "/military-fitness-calculator";
    public const string RepetitionsPath = "/push-up-pull-up-calculator";
    public const string RecruitsPath = RepetitionsPath + "/recruits";
    public const string MethodologyPath = "/methodology";
    public const string PrivacyPath = "/privacy";
    public const string HealthPath = "/health";
}

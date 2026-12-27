using GymCalculator.BLL.Services;

namespace GymRanker.Presentation.Models;

public sealed record LiftGuide(string Key, string Name, string Route, string Description,
    string Question, string Answer)
{
    public static readonly LiftGuide Bench = new("Bench", "Bench press", "BenchPercentile",
        "Find your bench press percentile by age, sex and bodyweight. See where a 225 lb bench ranks and what to lift to reach the 75th or 90th percentile.",
        "Should I use a paused or touch-and-go bench press?",
        "Use a paused single for a closer comparison with meet results. If you enter a touch-and-go lift, the calculator still ranks that load. It cannot estimate what you would press after a pause. Keep the same technique when you retest.");

    public static readonly LiftGuide Squat = new("Squat", "Squat", "SquatPercentile",
        "Compare your squat with meet results by age, sex and weight class. Check a 315 lb squat, browse raw squat targets and find your next load in kg or lb.",
        "Which squat should I enter?",
        "Use a barbell back squat at competition depth. A high partial, front squat or machine squat changes the movement. If you use knee wraps, check your federation’s equipment category before comparing with the raw table.");

    public static readonly LiftGuide Deadlift = new("Deadlift", "Deadlift", "DeadliftPercentile",
        "Rank your deadlift by age, sex and bodyweight. Check a 405 lb deadlift and compare loads for the 50th, 75th and 90th percentiles in raw competition.",
        "Does the deadlift comparison separate sumo and conventional?",
        "Both stances share one distribution. The data used here do not separate them. Use a barbell pull from the floor for the closest comparison. A trap bar, elevated blocks or lifting straps can change your result.");

    public static IReadOnlyList<LiftGuide> All { get; } = [Bench, Squat, Deadlift];
}

public sealed record LiftPage(LiftGuide Guide, StandardTable Standards);

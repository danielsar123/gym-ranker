namespace GymRanker.Tests.Fixtures;

internal static class ReferenceFixture
{
    // Use a frozen release for normal tests, or exercise another staged directory explicitly.
    internal static string Root { get; } = Environment.GetEnvironmentVariable("GYMRANKER_REFERENCE_DIR")
        ?? Path.Combine(AppContext.BaseDirectory, "Fixtures", "References");
}

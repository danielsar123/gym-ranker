namespace GymRanker.BLL.Models;

public sealed class DatasetManifest
{
    public static string FileName => CalculatorConstants.ManifestFileName;

    public int ManifestVersion { get; init; }
    public int MethodologyVersion { get; init; }
    public required string Source { get; init; }
    public DateOnly? SourceExportDate { get; init; }
    public string? SourceRevision { get; init; }
    public required string SourceFileName { get; init; }
    public required string SourceSha256 { get; init; }
    public DateTimeOffset GeneratedAtUtc { get; init; }
    public long RecordsRead { get; init; }
    public long RecordsUsed { get; init; }
    public required Dictionary<string, long> ExcludedRecords { get; init; }
    public required Dictionary<string, string> ArtifactSha256 { get; init; }
}

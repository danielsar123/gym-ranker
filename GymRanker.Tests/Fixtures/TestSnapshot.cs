using System.Security.Cryptography;
using System.Text.Json;
using GymCalculator.BLL.Services;
using GymRanker.BLL.Models;

namespace GymRanker.Tests.Fixtures;

internal sealed class TestSnapshot : IDisposable
{
    private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("GymRanker.Tests-");

    public TestSnapshot()
    {
        var fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures");
        foreach (var source in Directory.EnumerateFiles(fixtures, "precomputed_*.json"))
        {
            File.Copy(source, Path.Combine(_directory.FullName, Path.GetFileName(source)));
        }
    }

    public string PathForAge(string ageClass) =>
        Path.Combine(_directory.FullName, $"precomputed_{ageClass.Replace('-', '_')}.json");

    public PrecomputedStats CreateReader() => new(_directory.FullName, "precomputed_{ageClass}.json");

    public DatasetManifest CreateManifest(int manifestVersion = 1) => new()
    {
        ManifestVersion = manifestVersion,
        MethodologyVersion = 1,
        Source = "OpenPowerlifting",
        SourceExportDate = new DateOnly(2026, 1, 2),
        SourceRevision = "deadbeef",
        SourceFileName = "openpowerlifting-2026-01-02-deadbeef.csv",
        SourceSha256 = new string('A', 64),
        GeneratedAtUtc = new DateTimeOffset(2026, 1, 2, 12, 0, 0, TimeSpan.Zero),
        RecordsRead = 280,
        RecordsUsed = 275,
        ExcludedRecords = new Dictionary<string, long>
        {
            ["Place"] = 2,
            ["Age"] = 1,
            ["Sex"] = 1,
            ["Bodyweight"] = 1
        },
        ArtifactSha256 = Directory.EnumerateFiles(_directory.FullName, "precomputed_*.json")
            .ToDictionary(file => Path.GetFileName(file), file => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))))
    };

    public void WriteManifest(DatasetManifest manifest) => File.WriteAllText(
        Path.Combine(_directory.FullName, DatasetManifest.FileName), JsonSerializer.Serialize(manifest));

    public void Dispose() => _directory.Delete(recursive: true);
}

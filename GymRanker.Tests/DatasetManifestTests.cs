using GymRanker.Tests.Fixtures;

namespace GymRanker.Tests;

public sealed class DatasetManifestTests : IDisposable
{
    private readonly TestSnapshot _snapshot = new();

    [Fact]
    public void Valid_Manifest_Exposes_Provenance_And_Reads_Matching_Artifacts()
    {
        var manifest = _snapshot.CreateManifest();
        _snapshot.WriteManifest(manifest);

        var reader = _snapshot.CreateReader();

        Assert.NotNull(reader.Manifest);
        Assert.Equal(manifest.SourceExportDate, reader.Manifest.SourceExportDate);
        Assert.Equal(manifest.SourceRevision, reader.Manifest.SourceRevision);
        Assert.Equal(manifest.SourceSha256, reader.Manifest.SourceSha256);
        Assert.Equal(manifest.RecordsUsed, reader.Manifest.RecordsUsed);
        Assert.Equal(75, reader.ComputeGlobal("24-29", "M", "Dots", 300).Percentile);
        Assert.Equal(25, reader.ComputeGlobal("30-34", "M", "Dots", 300).Percentile);
    }

    [Fact]
    public void Reader_Rejects_Modified_Artifact()
    {
        _snapshot.WriteManifest(_snapshot.CreateManifest());
        File.AppendAllText(_snapshot.PathForAge("24-29"), " ");

        var reader = _snapshot.CreateReader();

        Assert.Throws<InvalidDataException>(() => reader.ComputeGlobal("24-29", "M", "Dots", 300));
    }

    [Fact]
    public void Reader_Rejects_An_Artifact_Absent_From_The_Manifest()
    {
        var manifest = _snapshot.CreateManifest();
        manifest.ArtifactSha256.Remove("precomputed_24_29.json");
        _snapshot.WriteManifest(manifest);

        var reader = _snapshot.CreateReader();

        Assert.Throws<InvalidDataException>(() => reader.ComputeGlobal("24-29", "M", "Dots", 300));
    }

    [Fact]
    public void Reader_Rejects_Unsupported_Manifest_Version()
    {
        _snapshot.WriteManifest(_snapshot.CreateManifest(manifestVersion: 2));

        Assert.Throws<InvalidDataException>(() => _snapshot.CreateReader());
    }

    [Fact]
    public void Reader_Rejects_Empty_Artifact_Inventory()
    {
        var manifest = _snapshot.CreateManifest();
        manifest.ArtifactSha256.Clear();
        _snapshot.WriteManifest(manifest);

        Assert.Throws<InvalidDataException>(() => _snapshot.CreateReader());
    }

    [Fact]
    public void Missing_Age_Artifact_Fails_Explicitly()
    {
        _snapshot.WriteManifest(_snapshot.CreateManifest());

        Assert.Throws<FileNotFoundException>(() =>
            _snapshot.CreateReader().ComputeGlobal("19-23", "M", "Dots", 300));
    }

    [Fact]
    public void Legacy_Snapshot_Without_Manifest_Remains_Readable()
    {
        var reader = _snapshot.CreateReader();

        Assert.Null(reader.Manifest);
        Assert.Equal(75, reader.ComputeGlobal("24-29", "M", "Dots", 300).Percentile);
    }

    [Fact]
    public void Cached_Partition_Remains_Stable_And_New_Reader_Verifies_Changed_File()
    {
        _snapshot.WriteManifest(_snapshot.CreateManifest());
        var reader = _snapshot.CreateReader();
        var original = reader.ComputeGlobal("24-29", "M", "Dots", 300);

        File.AppendAllText(_snapshot.PathForAge("24-29"), " ");

        var cached = reader.ComputeGlobal("24-29", "M", "Dots", 300);
        Assert.Equal(original.Percentile, cached.Percentile);
        Assert.Equal(original.SampleCount, cached.SampleCount);
        Assert.Same(original.Values, cached.Values);
        Assert.Throws<InvalidDataException>(() => _snapshot.CreateReader().ComputeGlobal("24-29", "M", "Dots", 300));
    }

    public void Dispose() => _snapshot.Dispose();
}

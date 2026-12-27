using System.Net;
using System.Security.Cryptography;
using System.Text.Json.Nodes;
using GymCalculator.BLL.Services;
using GymRanker.Presentation;
using GymRanker.Tests.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace GymRanker.Tests;

public sealed class ReferenceDatasetTests : IDisposable
{
    private readonly DirectoryInfo _temp = Directory.CreateTempSubdirectory("GymRanker.References-");
    private string Root => _temp.FullName;

    public ReferenceDatasetTests()
    {
        foreach (var folder in new[] { "GripStrength", "Military", "Repetitions" })
        {
            string target = Directory.CreateDirectory(Path.Combine(Root, folder)).FullName;
            foreach (string file in Directory.EnumerateFiles(Path.Combine(ReferenceFixture.Root, folder), "*.json"))
                File.Copy(file, Path.Combine(target, Path.GetFileName(file)));
        }
    }

    public void Dispose() => _temp.Delete(recursive: true);

    private void Change(string folder, string file, Action<JsonNode> change)
    {
        string path = Path.Combine(Root, folder, file);
        var json = JsonNode.Parse(File.ReadAllBytes(path))!;
        change(json);
        File.WriteAllText(path, json.ToJsonString());
        if (file == "dataset-manifest.json") return;
        // Exercise semantic checks even when the manifest matches the changed bytes.
        Change(folder, "dataset-manifest.json", doc =>
            doc["ArtifactSha256"]![file] = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))));
    }

    [Theory]
    [InlineData("GripStrength", "grip-v1.json")]
    [InlineData("Military", "military-v1.json")]
    [InlineData("Repetitions", "usmc-v1.json")]
    [InlineData("Repetitions", "norwegian-recruits-v1.json")]
    public void ExactBytesMustMatchManifest(string folder, string file)
    {
        File.AppendAllText(Path.Combine(Root, folder, file), " ");
        var error = Assert.Throws<InvalidDataException>(() =>
        {
            if (folder == "GripStrength") _ = new GripReference(Root);
            else if (folder == "Military") _ = new MilitaryComparison(Root);
            else _ = new RepetitionBenchmarks(Root);
        });
        Assert.Contains(file, error.Message);
    }

    [Theory]
    [InlineData("SchemaVersion")]
    [InlineData("Dataset")]
    [InlineData("ArtifactSha256")]
    public void WrongManifestIsRejected(string field)
    {
        Change("Repetitions", "dataset-manifest.json", json =>
        {
            if (field == "SchemaVersion") json[field] = 2;
            else if (field == "Dataset") json[field] = "Military";
            else json[field]!.AsObject().Remove("usmc-v1.json");
        });
        Assert.Throws<InvalidDataException>(() => new RepetitionBenchmarks(Root));
    }

    [Fact]
    public void GripCountsCannotExceedTheSurveyDenominator()
    {
        Change("GripStrength", "dataset-manifest.json", doc => doc["SurveyAdultCount"] = 100);
        Assert.Throws<InvalidDataException>(() => new GripReference(Root));
    }

    [Fact]
    public void ValidChecksumCannotOverrideGroupOrSourceRules()
    {
        Change("GripStrength", "grip-v1.json", data => data["Groups"]![0]!["Count"] = 199);
        Assert.Throws<InvalidDataException>(() => new GripReference(Root));
        Change("Military", "military-v1.json", data => data["Tests"]![0]!["Source"] = "file:///invalid");
        Assert.Throws<InvalidDataException>(() => new MilitaryComparison(Root));
        Change("Repetitions", "usmc-v1.json", data => data["Groups"]![0]!["End"] = 22);
        Assert.Throws<InvalidDataException>(() => new RepetitionBenchmarks(Root));
    }

    [Fact]
    public void MissingOrUnorderedQuartilesMustNotBeInterpretedAsZero()
    {
        Change("Repetitions", "norwegian-recruits-v1.json",
            data => data["Groups"]![0]!["Pull"]!["Median"] = -1);
        Assert.Throws<InvalidDataException>(() => new RepetitionBenchmarks(Root));
        Change("Repetitions", "norwegian-recruits-v1.json",
            data => data["Groups"]![0]!["Pull"]!.AsObject().Remove("Median"));
        Assert.Throws<System.Text.Json.JsonException>(() => new RepetitionBenchmarks(Root));
    }

    [Fact]
    public async Task RefreshUsesTheNewManifestOnlyOnNextLoad()
    {
        var services = new ServiceCollection();
        services.AddFitnessReferences(Root);
        using var app = services.BuildServiceProvider();
        var cached = app.GetRequiredService<RepetitionBenchmarks>();
        int previous = cached.Recruits.Single(g => g.Sex == "M").Pull.Median;
        Change("Repetitions", "norwegian-recruits-v1.json", data =>
        {
            var male = data["Groups"]!.AsArray().Single(g => g!["Sex"]!.GetValue<string>() == "M");
            male!["Pull"]!["Median"] = previous + 1;
        });
        Assert.Same(cached, app.GetRequiredService<RepetitionBenchmarks>());
        Assert.Equal(previous, cached.Recruits.Single(g => g.Sex == "M").Pull.Median);
        using var restarted = services.BuildServiceProvider();
        Assert.Equal(previous + 1, restarted.GetRequiredService<RepetitionBenchmarks>()
            .Recruits.Single(g => g.Sex == "M").Pull.Median);
        await using var site = new PlatformTests.Site(Root);
        await site.InitializeAsync();
        var page = await site.Client.GetStringAsync("/push-up-pull-up-calculator/recruits", TestContext.Current.CancellationToken);
        Assert.Contains($"{previous + 1} overhand pull-ups matched", page);
    }

    [Theory]
    [InlineData("run2", "Male", 615.5)]
    [InlineData("plank", "Female", 6000)]
    [InlineData("pull", "Female", 2.5)]
    [InlineData("agility", "Male", 15.41)]
    [InlineData("throw", "Female", 3.101)]
    [InlineData("thigh", "Male", 1000)]
    public void RejectsMilitaryLimitsThatCannotBeEnteredExactly(string key, string table, double limit)
    {
        Change("Military", "military-v1.json", data =>
        {
            var target = data["Tests"]!.AsArray()
                .SelectMany(t => t!["Requirements"]!.AsArray())
                .SelectMany(group => group!.AsArray())
                .First(t => t!["Key"]!.GetValue<string>() == key);
            target![table] = (decimal)limit;
        });
        Assert.Throws<InvalidDataException>(() => new MilitaryComparison(Root));
    }

    [Fact]
    public async Task MissingOrBrokenReferencesOnlyDisableAffectedCalculators()
    {
        File.Delete(Path.Combine(Root, "Military", "dataset-manifest.json"));
        File.WriteAllText(Path.Combine(Root, "Repetitions", "dataset-manifest.json"), "{");
        await using var site = new PlatformTests.Site(Root);
        await site.InitializeAsync();
        var token = TestContext.Current.CancellationToken;
        foreach (string path in new[] { "/military-fitness-calculator", "/push-up-pull-up-calculator", "/push-up-pull-up-calculator/recruits" })
        {
            using var response = await site.Client.GetAsync(path, token);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            Assert.True(response.Headers.CacheControl?.NoStore);
            string html = await response.Content.ReadAsStringAsync(token);
            Assert.Contains("noindex, follow", html);
            Assert.Contains("temporarily unavailable", html);
            Assert.DoesNotContain(Root, html);
        }
        Assert.Contains("Powerlifting", await site.Client.GetStringAsync("/", token));
        Assert.Contains("NHANES", await site.Client.GetStringAsync("/grip-strength", token));
    }
}

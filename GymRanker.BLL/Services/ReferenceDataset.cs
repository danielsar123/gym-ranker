using System.Security.Cryptography;
using System.Text.Json;
using GymRanker.BLL;

namespace GymCalculator.BLL.Services;

// One instance per loaded dataset. The application specifies every directory and file
// name. Manifest keys are checked against that list and never used to discover paths.
internal sealed class ReferenceDataset
{
    private sealed record Manifest(int SchemaVersion, string Dataset,
        Dictionary<string, string> ArtifactSha256, int? SurveyAdultCount = null);

    private static readonly JsonSerializerOptions Options = new()
    {
        AllowDuplicateProperties = false,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true
    };

    private readonly string _directory;
    private readonly Manifest _manifest;
    internal int? SurveyAdultCount => _manifest.SurveyAdultCount;

    internal ReferenceDataset(string root, string dataset, params string[] files)
    {
        _directory = Path.Combine(root, dataset);
        _manifest = Parse<Manifest>(File.ReadAllBytes(Path.Combine(_directory, CalculatorConstants.ManifestFileName)));
        if (_manifest.SchemaVersion != 1 || _manifest.Dataset != dataset ||
            _manifest.ArtifactSha256.Count != files.Length ||
            files.Any(file => !_manifest.ArtifactSha256.ContainsKey(file)))
            throw new InvalidDataException($"Unexpected {dataset} manifest or file list.");
    }

    internal T Read<T>(string file) where T : class
    {
        byte[] bytes = File.ReadAllBytes(Path.Combine(_directory, file));
        string digest = Convert.ToHexString(SHA256.HashData(bytes));
        if (!digest.Equals(_manifest.ArtifactSha256[file], StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Checksum mismatch for {file}.");

        return Parse<T>(bytes);
    }

    private static T Parse<T>(byte[] bytes) where T : class =>
        JsonSerializer.Deserialize<T>(bytes, Options)
        ?? throw new InvalidDataException($"Empty {typeof(T).Name} document.");

    internal static bool IsSource(string source) =>
        Uri.TryCreate(source, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps && uri.UserInfo.Length == 0;
}

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace GymCalculator.BLL.Services;

internal static class ReviewedReference
{
    // Match the generator's reviewed digests even with Windows checkout line endings.
    internal static T Read<T>(string resource, string expectedSha256) where T : class
    {
        using var stream = typeof(ReviewedReference).Assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidDataException($"Missing reference {resource}.");
        using var reader = new StreamReader(stream);
        string json = reader.ReadToEnd().ReplaceLineEndings("\n");
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(json)));
        if (hash != expectedSha256)
            throw new InvalidDataException($"Unexpected digest for {resource}.");
        return JsonSerializer.Deserialize<T>(json)
            ?? throw new InvalidDataException($"Empty reference {resource}.");
    }
}

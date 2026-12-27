using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.WebUtilities;

namespace GymRanker.Tests;

public sealed class CompetitionAvailabilityTests
{
    [Theory]
    [InlineData("/LiftStats/GlobalPercentile", "Sex=M&GlobalMetric=Dots&GlobalValue=300")]
    [InlineData("/LiftStats/SpecificPercentile", "Sex=M&Bodyweight=85&Unit=kg&Lift=Bench&LiftValue=150&Tested=Tested&Equipment=Raw")]
    public async Task MissingOrMismatchedPartitionsReturnPrivate503ForSavedLinksAndForms(string path, string inputs)
    {
        await using var site = new PlatformTests.Site();
        site.CorruptStandardsFile();
        await site.InitializeAsync();
        var cancellation = TestContext.Current.CancellationToken;
        var home = await site.Client.GetStringAsync("/", cancellation);
        var token = Regex.Match(home, """<input\b[^>]*name="__RequestVerificationToken"[^>]*value="([^"]+)"[^>]*>""");
        Assert.True(token.Success);

        // Ages 30–34 fail the manifest check. Ages 50–54 are absent from the fixture.
        foreach (int age in new[] { 32, 50 })
        {
            string query = $"{inputs}&Age={age}";
            using var saved = await site.Client.GetAsync($"{path}?{query}", cancellation);
            await AssertUnavailable(saved);

            var fields = QueryHelpers.ParseQuery(query).ToDictionary(x => x.Key, x => x.Value.ToString());
            fields["__RequestVerificationToken"] = token.Groups[1].Value;
            using var submitted = await site.Client.PostAsync(path, new FormUrlEncodedContent(fields), cancellation);
            await AssertUnavailable(submitted);
        }

        async Task AssertUnavailable(HttpResponseMessage response)
        {
            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            Assert.True(response.Headers.CacheControl?.NoStore);
            string html = await response.Content.ReadAsStringAsync(cancellation);
            Assert.Contains("temporarily unavailable", html);
            Assert.Contains("noindex, follow", html);
            Assert.DoesNotContain("rel=\"canonical\"", html);
            Assert.DoesNotContain("precomputed_", html);
            Assert.DoesNotContain("id=\"ecdf-data\"", html);
        }
    }
}

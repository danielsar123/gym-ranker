using System.Net;

namespace GymRanker.Tests;

public sealed class CanonicalPublicPathTests(PlatformTests.Site site) : IClassFixture<PlatformTests.Site>
{
    [Theory]
    [InlineData("/LiftStats", "/")]
    [InlineData("/liftstats/CREATE/", "/")]
    [InlineData("/BENCH-press-percentile-calculator/", "/bench-press-percentile-calculator")]
    [InlineData("/squat-percentile-calculator/", "/squat-percentile-calculator")]
    [InlineData("/DEADLIFT-percentile-calculator", "/deadlift-percentile-calculator")]
    [InlineData("/ONE-rep-max-calculator/", "/one-rep-max-calculator")]
    [InlineData("/GRIP-STRENGTH/", "/grip-strength")]
    [InlineData("/military-fitness-calculator/", "/military-fitness-calculator")]
    [InlineData("/PUSH-UP-PULL-UP-CALCULATOR/", "/push-up-pull-up-calculator")]
    [InlineData("/push-up-pull-up-calculator/Recruits/", "/push-up-pull-up-calculator/recruits")]
    [InlineData("/Methodology", "/methodology")]
    [InlineData("/privacy/", "/privacy")]
    public async Task PublicAliasesRedirectDirectlyToCanonicalPath(string alias, string target)
    {
        const string query = "?utm_source=local&term=bench%20press";
        foreach (var method in new[] { HttpMethod.Get, HttpMethod.Head })
        {
            using var request = new HttpRequestMessage(method, alias + query);
            using var response = await site.Client.SendAsync(request, TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.PermanentRedirect, response.StatusCode);
            Assert.Equal(target + query, response.Headers.Location?.OriginalString);

            // A HEAD probe following this 308 must reach the same page as a GET.
            using var follow = new HttpRequestMessage(method, response.Headers.Location);
            using var page = await site.Client.SendAsync(follow, TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.OK, page.StatusCode);
            Assert.Equal("text/html", page.Content.Headers.ContentType?.MediaType);
            if (method == HttpMethod.Head)
                Assert.Empty(await page.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken));
        }
    }

    [Theory]
    [InlineData("/", "/")]
    [InlineData("/LiftStats/Create/", "/")]
    [InlineData("/Grip-Strength/", "/grip-strength")]
    [InlineData("/One-Rep-Max-Calculator/", "/one-rep-max-calculator")]
    [InlineData("/bench-press-percentile-calculator", "/bench-press-percentile-calculator")]
    public async Task WwwAndPathAliasesConsolidateInOneRedirect(string alias, string target)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, alias + "?unit=lb");
        request.Headers.Host = "www.rankmylift.com";
        using var response = await site.Client.SendAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.PermanentRedirect, response.StatusCode);
        Assert.Equal("https://rankmylift.com" + target + "?unit=lb", response.Headers.Location?.OriginalString);
    }

    [Theory]
    [InlineData("www.rankmylift.com", "/LiftStats/GlobalPercentile?Sex=M&Age=25&GlobalMetric=Dots&GlobalValue=300")]
    [InlineData("www.rankmylift.com.example", "/")]
    [InlineData("rankmylift.com", "/")]
    public async Task ResultAndOtherHostsStayOnTheirOwnOrigin(string host, string path)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Host = host;
        using var response = await site.Client.SendAsync(request, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }

    [Theory]
    [InlineData("/LiftStats/Create/123")]
    [InlineData("/liftstats/create/not-a-page/")]
    [InlineData("/unknown-page/")]
    public async Task UnknownPageIsNotAnotherHomepage(string path)
    {
        using var response = await site.Client.GetAsync(path, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Null(response.Headers.Location);
    }

    [Theory]
    [InlineData("/GRIP-strength/")]
    [InlineData("/ONE-rep-max-calculator/")]
    public async Task FormPostRetainsAntiforgeryValidationEvenOnMixedCasePath(string path)
    {
        using var response = await site.Client.PostAsync(path, null, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(response.Headers.Location);
        Assert.True(response.Headers.CacheControl?.NoStore);
    }

    [Fact]
    public async Task HealthProbeStaysAvailableOutsideSearch()
    {
        using var response = await site.Client.GetAsync("/health", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("noindex", Assert.Single(response.Headers.GetValues("X-Robots-Tag")));
    }
}

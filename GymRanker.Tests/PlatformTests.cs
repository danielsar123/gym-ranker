using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using GymCalculator.BLL.Services;
using GymRanker.Presentation;
using GymRanker.Presentation.Controllers;
using GymRanker.Tests.Fixtures;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GymRanker.Tests;

// Exercise the production controllers, Razor views and model binding without a production snapshot.
public sealed class PlatformTests(PlatformTests.Site site) : IClassFixture<PlatformTests.Site>
{
    public sealed class Site : IAsyncLifetime
    {
        private readonly TestSnapshot _snapshot = new();
        private readonly WebApplication _app;
        public HttpClient Client { get; } = new(new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false });

        public Site() : this(ReferenceFixture.Root) { }

        internal Site(string referenceRoot)
        {
            _snapshot.WriteManifest(_snapshot.CreateManifest());
            // The fixture runs on HTTP loopback. Test the production policy separately.
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                ContentRootPath = AppContext.BaseDirectory,
                EnvironmentName = "Development"
            });
            builder.Logging.ClearProviders();
            builder.WebHost.ConfigureKestrel(server => server.Listen(IPAddress.Loopback, 0));
            builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
            builder.Services.AddControllersWithViews().AddApplicationPart(typeof(GripController).Assembly);
            builder.Services.AddCalculatorSecurity(builder.Environment);
            builder.Services.AddSingleton(_snapshot.CreateReader());
            builder.Services.AddScoped<LiftAnalysisService>();
            builder.Services.AddSingleton<LiftStandards>();
            builder.Services.AddHealthChecks();
            builder.Services.AddFitnessReferences(referenceRoot);
            _app = builder.Build();
            _app.UseCalculatorSecurity();
            _app.UseCanonicalPublicPaths();
            _app.MapHealthChecks("/health");
            _app.MapControllerRoute("default", "{controller=LiftStats}/{action=Create}/{id?}");
        }

        public async ValueTask InitializeAsync()
        {
            await _app.StartAsync();
            Client.BaseAddress = new Uri(_app.Urls.Single());
        }

        internal void CorruptStandardsFile() => File.AppendAllText(_snapshot.PathForAge("30-34"), " ");

        public async ValueTask DisposeAsync()
        {
            Client.Dispose();
            await _app.DisposeAsync();
            _snapshot.Dispose();
        }
    }

    private const string Grip = "/grip-strength";
    private const string OneRepMax = "/one-rep-max-calculator";
    private const string MaxResult = "id=\"max-result\"";
    private const string Reps = "/push-up-pull-up-calculator";
    private const string Recruits = Reps + "/recruits";
    private const string Military = "/military-fitness-calculator";
    private const string TokenName = "__RequestVerificationToken";

    [Fact]
    public async Task DamagedStandardsDoNotBecomeAnIndexableErrorPage()
    {
        await using var invalid = new Site();
        invalid.CorruptStandardsFile();
        await invalid.InitializeAsync();
        using var response = await invalid.Client.GetAsync("/bench-press-percentile-calculator", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore);
        var html = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        AssertPrivate(html);
        Assert.DoesNotContain("<table", html);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/bench-press-percentile-calculator")]
    [InlineData("/squat-percentile-calculator")]
    [InlineData("/deadlift-percentile-calculator")]
    [InlineData(OneRepMax)]
    [InlineData(Grip)]
    [InlineData(Reps)]
    [InlineData(Recruits)]
    [InlineData(Military)]
    [InlineData("/methodology")]
    [InlineData("/privacy")]
    public async Task PublicPagesExposeNavigationAndCanonicalMetadata(string path)
    {
        using var response = await site.Client.GetAsync(path, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        AssertSecurityHeaders(response);
        var html = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.DoesNotMatch(@"(?i)<style\b|\sstyle\s*=|\son(?:click|load|error)\s*=", html);
        if (path == "/privacy") Assert.Contains("free, noncommercial personal project", html);
        var nav = Regex.Match(html, @"(?s)<nav\b.*?</nav>").Value;
        foreach (var href in new[] { "/", OneRepMax, Grip, Reps, Military, "/methodology" })
            Assert.Contains($"href=\"{href}\"", nav);
        if (path == Reps) Assert.Contains($"href=\"{Recruits}\"", html);

        var url = "https://rankmylift.com" + path;
        Assert.DoesNotContain("noindex", html);
        Assert.Contains($"rel=\"canonical\" href=\"{url}\"", html);
        Assert.Contains($"property=\"og:url\" content=\"{url}\"", html);
        if (path is "/methodology" or "/privacy")
        {
            Assert.DoesNotContain("keypad.js", html);
            Assert.DoesNotContain("entry-pad", html);
            return;
        }

        Assert.Contains("src=\"/js/keypad.js", html);
        Assert.Contains("href=\"/css/keypad.css", html);
        var keypad = Assert.Single(Regex.Matches(html, @"(?s)<dialog id=""entry-pad"".*?</dialog>"));
        Assert.DoesNotContain("<form", keypad.Value);
        Assert.DoesNotContain("type=\"submit\"", keypad.Value);
        Assert.True(response.Headers.CacheControl?.NoStore);
        var forms = Regex.Matches(html, @"(?s)<form\b.*?</form>");
        Assert.NotEmpty(forms);
        foreach (Match form in forms)
        {
            Assert.Contains("method=\"post\"", form.Value);
            Assert.Single(Regex.Matches(form.Value, $"name=\"{TokenName}\""));
        }

        var script = StructuredData(html);
        Assert.True(script.Success);
        using var data = JsonDocument.Parse(script.Groups[1].Value);
        var app = Assert.Single(data.RootElement.GetProperty("@graph").EnumerateArray(),
            item => item.GetProperty("@type").GetString() == "WebApplication");
        Assert.Equal(url, app.GetProperty("url").GetString());
        Assert.True(app.GetProperty("isAccessibleForFree").GetBoolean());
    }

    [Theory]
    [InlineData("/bench-press-percentile-calculator", "Bench", "Bench press", "225")]
    [InlineData("/squat-percentile-calculator", "Squat", "Squat", "315")]
    [InlineData("/deadlift-percentile-calculator", "Deadlift", "Deadlift", "405")]
    public async Task LiftGuidesOfferLinkedFormsExamplesAndPublicTables(string path, string key, string name, string pounds)
    {
        var cancellation = TestContext.Current.CancellationToken;
        var home = await site.Client.GetStringAsync("/", cancellation);
        Assert.Contains($"href=\"{path}\"", home);
        var methods = await site.Client.GetStringAsync("/methodology", cancellation);
        Assert.Contains($"href=\"{path}#standards\"", methods);
        var html = await site.Client.GetStringAsync(path, cancellation);
        Assert.Contains("action=\"/LiftStats/SpecificPercentile\"", html);
        Assert.Contains($"name=\"Lift\" value=\"{key}\"", html);
        Assert.DoesNotContain("id=\"score-form\"", html);
        Assert.Contains($"<span aria-current=\"page\">{name}</span>", html);
        Assert.Contains("<caption>Men", html);
        Assert.Contains("<td>40</td>", html);
        Assert.Contains($"25%</strong> of 40 matching raw, tested competition results were at or below {pounds} lb", html);
        Assert.Contains("datetime=\"2026-01-02\"", html);
        var scripts = Regex.Matches(html, StructuredPattern);
        Assert.Equal(2, scripts.Count);
        using var breadcrumbs = JsonDocument.Parse(scripts[1].Groups[1].Value);
        Assert.Equal("BreadcrumbList", breadcrumbs.RootElement.GetProperty("@type").GetString());
        var items = breadcrumbs.RootElement.GetProperty("itemListElement");
        Assert.Equal("https://rankmylift.com/", items[0].GetProperty("item").GetString());
        Assert.Equal(name, items[1].GetProperty("name").GetString());
        Assert.Equal("https://rankmylift.com" + path, items[1].GetProperty("item").GetString());
    }

    [Theory]
    [InlineData(OneRepMax, "Unit=kg&Weight=80&Reps=5&TargetWeight=85", MaxResult, "TargetWeight=85.555")]
    [InlineData(OneRepMax, "Unit=lb&Weight=135.25&Reps=1", MaxResult, "Weight=82,5")]
    [InlineData(OneRepMax, "Unit=lb&Weight=225&Reps=7&TargetWeight=230.25", MaxResult, "TargetWeight=2500.01")]
    [InlineData(OneRepMax, "Unit=kg&Weight=100&Reps=3&TargetWeight=100", MaxResult, "Weight=1e2")]
    [InlineData(OneRepMax, "Unit=kg&Weight=0.01&Reps=10&TargetWeight=", MaxResult, "Reps=11")]
    [InlineData(OneRepMax, "Unit=lb&Weight=2500&Reps=1&TargetWeight=2500", MaxResult, "Unit=oz")]
    [InlineData(Grip, "Sex=M&AgeBand=70&Left=78&Right=78&Unit=lb", "156 lb before conversion", "AgeBand=19")]
    [InlineData(Reps, "Group=M&Age=21&Push=87&Pull=15", "73 / 100 points", "Age=22")]
    [InlineData(Recruits, "Group=F&Pull=0", "Matches both", "Pull=-1")]
    [InlineData(Military, "Table=M&Stats[run24]=12:00&Stats[pushNZ]=15", "1 of 5 tests fully met", "Stats[run24]=12:60")]
    [InlineData("/LiftStats/GlobalPercentile", "Sex=M&Age=25&GlobalMetric=Dots&GlobalValue=300", "<strong>75<sup>th</sup></strong> percentile", "GlobalValue=bad", "/")]
    [InlineData("/LiftStats/SpecificPercentile", "Sex=M&Age=25&Bodyweight=80&Unit=kg&Lift=Bench&LiftValue=100&Tested=Tested&Equipment=All", "125 kg", "LiftValue=-1", "/")]
    [InlineData("/LiftStats/SpecificPercentile", "Sex=M&Age=32&Bodyweight=85&Unit=kg&Lift=Bench&LiftValue=150&Tested=Tested&Equipment=Raw", "<strong>50<sup>th</sup></strong> percentile", "LiftValue=bad", "/bench-press-percentile-calculator")]
    public async Task FormRequiresTokenAndProtectsResultsAndErrors(string path, string inputs, string result, string badField, string? source = null)
    {
        var cancellation = TestContext.Current.CancellationToken;
        var html = await site.Client.GetStringAsync(source ?? path, cancellation);
        if (source != null)
        {
            html = Assert.Single(Regex.Matches(html, @"(?s)<form\b.*?</form>"),
                match => match.Value.Contains($"action=\"{path}\"")).Value;
        }
        var token = Regex.Match(html, """<input\b[^>]*name="__RequestVerificationToken"[^>]*value="([^"]+)"[^>]*>""");
        Assert.True(token.Success);

        var form = QueryHelpers.ParseQuery(inputs).ToDictionary(x => x.Key, x => x.Value.ToString());
        using var missingToken = await site.Client.PostAsync(path, new FormUrlEncodedContent(form), cancellation);
        Assert.Equal(HttpStatusCode.BadRequest, missingToken.StatusCode);
        Assert.True(missingToken.Headers.CacheControl?.NoStore);
        var recover = await missingToken.Content.ReadAsStringAsync(cancellation);
        AssertPrivate(recover);
        Assert.Contains("Reopen calculator", recover);
        if (source != null)
            Assert.Contains(path.EndsWith("GlobalPercentile") ? "href=\"/#score-form\"" : "href=\"/#lift-form\"", recover);
        Assert.DoesNotContain(result, recover);

        form[TokenName] = token.Groups[1].Value;
        var success = await Submit();
        Assert.Contains(result, success);
        Assert.Contains("class=\"result-note\"", success);
        var change = QueryHelpers.ParseQuery(badField).Single();
        form[change.Key] = change.Value.ToString();
        var invalid = await Submit();
        Assert.DoesNotContain(result, invalid);
        Assert.Matches("field-validation-error|validation-summary-errors", invalid);

        async Task<string> Submit()
        {
            using var response = await site.Client.PostAsync(path, new FormUrlEncodedContent(form), cancellation);
            response.EnsureSuccessStatusCode();
            AssertSecurityHeaders(response);
            Assert.Equal("noindex, follow", Assert.Single(response.Headers.GetValues("X-Robots-Tag")));
            Assert.Equal(string.Empty, response.RequestMessage!.RequestUri!.Query);
            Assert.True(response.Headers.CacheControl?.NoStore);
            var page = await response.Content.ReadAsStringAsync(cancellation);
            AssertPrivate(page);
            return page;
        }
    }

    [Fact]
    public async Task OneRepMaxDisplaysOnlyEstimatesCalculatedFromThePostedSet()
    {
        var cancellation = TestContext.Current.CancellationToken;
        const string url = OneRepMax + "?Unit=lb&Weight=137.53&Reps=8&TargetWeight=142.91";
        var landing = await site.Client.GetStringAsync(url, cancellation);
        Assert.DoesNotContain(MaxResult, landing);
        Assert.DoesNotContain("137.53", landing);
        Assert.DoesNotContain("142.91", landing);
        var token = Regex.Match(landing, """name="__RequestVerificationToken"[^>]*value="([^"]+)"[^>]*>""");
        Assert.True(token.Success);
        var fields = new Dictionary<string, string>
        {
            [TokenName] = token.Groups[1].Value, ["Unit"] = "kg", ["Weight"] = "80",
            ["Reps"] = "5", ["TargetWeight"] = "85"
        };
        using var response = await site.Client.PostAsync(url, new FormUrlEncodedContent(fields), cancellation);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync(cancellation);
        AssertPrivate(html);
        Assert.Contains(MaxResult, html);
        var result = html[html.IndexOf(MaxResult, StringComparison.Ordinal)..];
        var text = WebUtility.HtmlDecode(Regex.Replace(result, "<[^>]+>", " "));
        Assert.Matches(@"\b90\s*kg\b", text);
        Assert.DoesNotContain("90.01 kg", text);
        Assert.Matches(@"\b85\s*kg\b", text);
        Assert.Matches(@"\b3\s*(?:reps|repetitions)\b", text);
    }

    [Theory]
    [InlineData(OneRepMax, "Unit=kg&Weight=80&Reps=5&TargetWeight=85")]
    [InlineData("/LiftStats/GlobalPercentile", "Sex=M&Age=25&GlobalMetric=Dots&GlobalValue=300")]
    [InlineData("/LiftStats/SpecificPercentile", "Sex=M&Age=25&Bodyweight=80&Unit=kg&Lift=Bench&LiftValue=100&Tested=Tested&Equipment=All")]
    public async Task LiftPostsIgnoreMeasurementsInTheQueryString(string path, string inputs)
    {
        var cancellation = TestContext.Current.CancellationToken;
        var home = await site.Client.GetStringAsync("/", cancellation);
        var token = Regex.Match(home, """name="__RequestVerificationToken"[^>]*value="([^"]+)"[^>]*>""");
        Assert.True(token.Success);
        var fields = new Dictionary<string, string> { [TokenName] = token.Groups[1].Value };
        using var response = await site.Client.PostAsync($"{path}?{inputs}", new FormUrlEncodedContent(fields), cancellation);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync(cancellation);
        AssertPrivate(html);
        Assert.Contains("field-validation-error", html);
        Assert.DoesNotContain("id=\"ecdf-data\"", html);
        Assert.DoesNotContain(MaxResult, html);
    }

    [Theory]
    [InlineData("GlobalPercentile?Sex=M&Age=25&GlobalMetric=Dots&GlobalValue=300", "<strong>75<sup>th</sup></strong> percentile")]
    [InlineData("SpecificPercentile?Sex=M&Age=25&Bodyweight=80&Unit=kg&Lift=Bench&LiftValue=100&Tested=Tested&Equipment=All", "125 kg")]
    [InlineData("SpecificPercentile?Sex=M&Age=25&Bodyweight=90&Unit=kg&Lift=Squat&LiftValue=150&Tested=Tested&Equipment=All", "Not enough results")]
    [InlineData("SpecificPercentile?Sex=M&Age=25&Bodyweight=80&Unit=kg&Lift=Bench&LiftValue=-1&Tested=Tested&Equipment=All", "field-validation-error")]
    [InlineData("GlobalPercentile?Sex=M&Age=25&GlobalMetric=Dots&GlobalValue=bad", "field-validation-error")]
    public async Task LiftQueriesRenderResultsAndErrorsOutsideSearchIndex(string query, string expected)
    {
        using var response = await site.Client.GetAsync("/LiftStats/" + query, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl?.NoStore);
        var html = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        AssertPrivate(html);
        Assert.Contains(expected, html);
        Assert.DoesNotContain("cdn.jsdelivr.net", html);
        if (html.Contains("id=\"ecdf-data\""))
        {
            Assert.Contains("id=\"ecdfChart\"", html);
            Assert.Contains("/js/ecdf-chart.js", html);
            Assert.Contains("class=\"result-note\"", html);
        }
    }

    [Theory]
    [InlineData("GlobalPercentile?Sex=M&Age=25&GlobalMetric=Dots&GlobalValue=300", 1, 0)]
    [InlineData("SpecificPercentile?Sex=M&Age=25&Bodyweight=80&Unit=kg&Lift=Bench&LiftValue=100&Tested=Tested&Equipment=All", 1, 2.5)]
    [InlineData("SpecificPercentile?Sex=M&Age=25&Bodyweight=176&Unit=lb&Lift=Bench&LiftValue=220&Tested=Tested&Equipment=All", 2.20462, 5)]
    public async Task ChartReceivesConversionAndTargetStepForTheSelectedUnit(string query, double units, double step)
    {
        var html = await site.Client.GetStringAsync("/LiftStats/" + query, TestContext.Current.CancellationToken);
        var config = Regex.Match(html, """(?s)<script id="ecdf-data"[^>]*>(.*?)</script>""");
        Assert.True(config.Success);
        using var data = JsonDocument.Parse(config.Groups[1].Value);
        Assert.Equal(units, data.RootElement.GetProperty("unitsPerKg").GetDouble());
        Assert.Equal(step, data.RootElement.GetProperty("targetStep").GetDouble());
        Assert.Equal(100, data.RootElement.GetProperty("maxPercentile").GetInt32());
        if (step > 0) Assert.Contains("data-minimum-gap=\"0.01\"", html);
    }

    private static void AssertPrivate(string html)
    {
        Assert.Contains("noindex, follow", html);
        Assert.DoesNotContain("rel=\"canonical\"", html);
        Assert.False(StructuredData(html).Success);
        Assert.DoesNotContain("og:url", html);
    }

    internal static void AssertSecurityHeaders(HttpResponseMessage response)
    {
        Assert.Equal("DENY", Assert.Single(response.Headers.GetValues("X-Frame-Options")));
        Assert.Equal("nosniff", Assert.Single(response.Headers.GetValues("X-Content-Type-Options")));
        Assert.Equal("no-referrer", Assert.Single(response.Headers.GetValues("Referrer-Policy")));
        var csp = Assert.Single(response.Headers.GetValues("Content-Security-Policy"));
        foreach (var directive in new[] { "default-src 'self'", "script-src 'self'", "style-src 'self'",
            "object-src 'none'", "frame-ancestors 'none'", "form-action 'self'", "base-uri 'none'" })
            Assert.Contains(directive, csp);
        Assert.DoesNotContain("unsafe-", csp);
    }

    // Razor can encode the plus sign in the media type as an HTML character reference.
    private const string StructuredPattern = """(?s)<script[^>]*type="application/ld(?:\+|&#x2B;)json"[^>]*>(.*?)</script>""";
    private static Match StructuredData(string html) => Regex.Match(html, StructuredPattern);
}

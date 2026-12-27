using System.Net;
using GymRanker.Presentation;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GymRanker.Tests;

public sealed class CalculatorSecurityTests
{
    [Theory]
    [InlineData("Production", CookieSecurePolicy.Always)]
    [InlineData("Staging", CookieSecurePolicy.Always)]
    [InlineData("Development", CookieSecurePolicy.SameAsRequest)]
    public async Task AntiforgeryCookiesRequireHttpsOutsideDevelopment(string environment, CookieSecurePolicy secure)
    {
        await using var app = BuildTestApp(environment);
        var cookie = app.Services.GetRequiredService<IOptions<AntiforgeryOptions>>().Value.Cookie;
        Assert.Equal(secure, cookie.SecurePolicy);
        Assert.True(cookie.HttpOnly);
        Assert.Equal(SameSiteMode.Strict, cookie.SameSite);
    }

    [Fact]
    public async Task UnexpectedErrorsKeepDefensiveHeadersAndDoNotDiscloseDetails()
    {
        await using var app = BuildTestApp("Production");
        app.UseCalculatorSecurity();
        app.Run(context => throw new InvalidOperationException("Test-only internal detail"));
        await app.StartAsync(TestContext.Current.CancellationToken);
        using var client = new HttpClient(new HttpClientHandler { UseProxy = false, AllowAutoRedirect = false });
        client.BaseAddress = new Uri(app.Urls.Single());
        var policies = new HashSet<string>();

        foreach (var method in new[] { HttpMethod.Get, HttpMethod.Post })
        {
            using var request = new HttpRequestMessage(method, "/sample?query=private-example");
            using var response = await client.SendAsync(request, TestContext.Current.CancellationToken);
            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            Assert.True(response.Headers.CacheControl?.NoStore);
            Assert.Equal("noindex, follow", Assert.Single(response.Headers.GetValues("X-Robots-Tag")));
            PlatformTests.AssertSecurityHeaders(response);
            var policy = Assert.Single(response.Headers.GetValues("Content-Security-Policy"));
            Assert.Contains("'nonce-", policy);
            Assert.True(policies.Add(policy));

            var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
            Assert.Contains("Something went wrong", body);
            Assert.Contains("noindex, follow", body);
            Assert.DoesNotContain("internal detail", body);
            Assert.DoesNotContain("private-example", body);
            Assert.DoesNotContain("InvalidOperationException", body);
        }
    }

    private static WebApplication BuildTestApp(string environment)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ContentRootPath = AppContext.BaseDirectory,
            EnvironmentName = environment
        });
        builder.Logging.ClearProviders();
        builder.WebHost.ConfigureKestrel(server => server.Listen(IPAddress.Loopback, 0));
        builder.Services.AddCalculatorSecurity(builder.Environment);
        return builder.Build();
    }
}

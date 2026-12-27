using System.Security.Cryptography;

namespace GymRanker.Presentation;

public static class CalculatorSecurity
{
    public static void AddCalculatorSecurity(this IServiceCollection services, IHostEnvironment environment)
    {
        services.AddAntiforgery(options =>
        {
            options.Cookie.SecurePolicy = environment.IsDevelopment()
                ? CookieSecurePolicy.SameAsRequest
                : CookieSecurePolicy.Always;
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Strict;
        });
    }

    public static void UseCalculatorSecurity(this WebApplication app)
    {
        // Register first so the headers survive response clearing, redirects and static files.
        app.Use((context, next) =>
        {
            context.Response.OnStarting(ApplyHeaders, context);
            return next(context);
        });

        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        else
        {
            app.UseExceptionHandler(error => error.Run(WriteServerError));
            app.UseHsts();
        }
    }

    private static Task ApplyHeaders(object state)
    {
        var context = (HttpContext)state;
        var response = context.Response;
        var headers = response.Headers;
        headers.XContentTypeOptions = "nosniff";
        headers.XFrameOptions = "DENY";
        headers["Referrer-Policy"] = "no-referrer";

        // Local scripts need no inline permissions. Cloudflare can use this single-response
        // nonce for JavaScript Detections when that feature is enabled at the edge.
        var nonce = response.ContentType?.StartsWith("text/html", StringComparison.OrdinalIgnoreCase) == true
            ? $" 'nonce-{Convert.ToBase64String(RandomNumberGenerator.GetBytes(18))}'"
            : "";
        headers.ContentSecurityPolicy = $"default-src 'self'; script-src 'self'{nonce}; style-src 'self'; " +
            "object-src 'none'; base-uri 'none'; frame-ancestors 'none'; form-action 'self'";

        if (HttpMethods.IsPost(context.Request.Method) || response.StatusCode >= 400)
        {
            headers.CacheControl = "no-store";
            headers["X-Robots-Tag"] = "noindex, follow";
        }
        return Task.CompletedTask;
    }

    // Keep unexpected failures independent of routing, MVC, datasets and the original method.
    private static Task WriteServerError(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "text/html; charset=utf-8";
        return context.Response.WriteAsync("""
            <!doctype html>
            <html lang="en">
            <head>
                <meta charset="utf-8">
                <meta name="viewport" content="width=device-width, initial-scale=1">
                <meta name="robots" content="noindex, follow">
                <title>Something went wrong | RankMyLift</title>
                <link rel="stylesheet" href="/css/rank.css">
                <link rel="stylesheet" href="/css/result.css">
            </head>
            <body>
                <main class="gym-stage result-stage">
                    <section class="panel result-panel">
                        <h1>Something went wrong</h1>
                        <p class="comparison">We couldn't load this page. Please try again in a moment.</p>
                        <a class="primary try-another" href="/">Back to RankMyLift</a>
                    </section>
                </main>
            </body>
            </html>
            """);
    }
}

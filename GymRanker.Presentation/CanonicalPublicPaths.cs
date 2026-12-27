using GymRanker.BLL;

namespace GymRanker.Presentation;

public static class CanonicalPublicPaths
{
    // Normalize only public landing pages. Calculation URLs and POSTs retain their
    // original routing, validation, caching and indexing rules.
    private static readonly HashSet<string> Pages = new(StringComparer.OrdinalIgnoreCase)
    {
        CalculatorConstants.BenchPath,
        CalculatorConstants.SquatPath,
        CalculatorConstants.DeadliftPath,
        CalculatorConstants.RepMaxPath,
        CalculatorConstants.GripPath,
        CalculatorConstants.MilitaryPath,
        CalculatorConstants.RepetitionsPath,
        CalculatorConstants.RecruitsPath,
        CalculatorConstants.MethodologyPath,
        CalculatorConstants.PrivacyPath
    };

    public static IApplicationBuilder UseCanonicalPublicPaths(this IApplicationBuilder app) =>
        app.Use((context, next) =>
        {
            var request = context.Request;
            var path = request.Path.Value?.TrimEnd('/') ?? "";
            if (path.Equals(CalculatorConstants.HealthPath, StringComparison.OrdinalIgnoreCase))
                context.Response.Headers["X-Robots-Tag"] = "noindex";

            if (!HttpMethods.IsGet(request.Method) && !HttpMethods.IsHead(request.Method))
                return next(context);

            var useApex = request.Host.Host.Equals(CalculatorConstants.WwwHost, StringComparison.OrdinalIgnoreCase);
            string? target;
            if (path.Length == 0
                || path.Equals("/LiftStats", StringComparison.OrdinalIgnoreCase)
                || path.Equals("/LiftStats/Create", StringComparison.OrdinalIgnoreCase))
                target = "/";
            else if (path.StartsWith("/LiftStats/Create/", StringComparison.OrdinalIgnoreCase))
            {
                // The conventional MVC route accepts an unused id on the homepage.
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return Task.CompletedTask;
            }
            else if (!Pages.TryGetValue(path, out target))
                return next(context);

            if (!useApex && request.Path.Value == target)
                return next(context);

            var destination = request.PathBase.Add(new PathString(target)).ToUriComponent();
            if (useApex)
                destination = CalculatorConstants.SiteOrigin + destination;
            context.Response.Redirect(destination + request.QueryString.ToUriComponent(), permanent: true, preserveMethod: true);
            return Task.CompletedTask;
        });
}

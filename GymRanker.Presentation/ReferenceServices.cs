using GymCalculator.BLL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text.Json;

namespace GymRanker.Presentation;

public static class ReferenceServices
{
    // Load each set on its first request. A broken release must not prevent unrelated
    // calculators from starting or cause fallback to stale values.
    public static void AddFitnessReferences(this IServiceCollection services, string root)
    {
        services.AddSingleton(_ => Load(() => new GripReference(root)));
        services.AddSingleton(_ => Load(() => new MilitaryComparison(root)));
        services.AddSingleton(_ => Load(() => new RepetitionBenchmarks(root)));
        services.Configure<MvcOptions>(options => options.Filters.Add(new ReferenceErrorFilter()));
    }

    // Wrap only reference reads. Unrelated application failures must reach the 500 handler.
    internal static T Load<T>(Func<T> read)
    {
        try { return read(); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException or JsonException)
        {
            throw new ReferenceLoadException(typeof(T).Name, error);
        }
    }

    private sealed class ReferenceLoadException(string name, Exception inner)
        : Exception($"Unable to load {name}. Check the reference directory and manifest.", inner);

    private sealed class ReferenceErrorFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is not ReferenceLoadException error) return;
            context.HttpContext.RequestServices.GetRequiredService<ILogger<ReferenceErrorFilter>>()
                .LogError(error, "Calculator reference unavailable");
            context.HttpContext.Response.Headers.CacheControl = "no-store";
            context.Result = new ViewResult { ViewName = "ReferenceUnavailable", StatusCode = StatusCodes.Status503ServiceUnavailable };
            context.ExceptionHandled = true;
        }
    }
}

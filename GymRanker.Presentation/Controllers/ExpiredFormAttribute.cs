using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Core.Infrastructure;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GymRanker.Presentation.Controllers;

// Invalid antiforgery tokens short-circuit before the action and its normal result filters.
[AttributeUsage(AttributeTargets.Class)]
public sealed class ExpiredFormAttribute : Attribute, IAlwaysRunResultFilter
{
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not IAntiforgeryValidationFailedResult) return;
        context.HttpContext.Response.Headers.CacheControl = "no-store";
        context.Result = new ViewResult { ViewName = "ExpiredForm", StatusCode = StatusCodes.Status400BadRequest };
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}

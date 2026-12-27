using System.Globalization;
using GymCalculator.BLL.Services;
using GymRanker.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymRanker.Presentation.Controllers;

[ExpiredForm]
public class RepMaxController : Controller
{
    private const string RoutePath = "/one-rep-max-calculator";

    [AcceptVerbs("GET", "HEAD", Route = RoutePath, Name = "RepMax")]
    public IActionResult Index() => View(new RepMaxForm { Unit = "kg" });

    [HttpPost(RoutePath)]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Calculate([FromForm] RepMaxForm form)
    {
        ViewData["NoIndex"] = true;
        var weight = ReadLoad(form.Weight, nameof(form.Weight));
        var target = ReadLoad(form.TargetWeight, nameof(form.TargetWeight));
        if (ModelState.IsValid && weight.HasValue && form.Reps.HasValue)
            form.Result = new RepMaxEstimate(weight.Value, form.Reps.Value, target);

        return View("Index", form);
    }

    private decimal? ReadLoad(string? raw, string field)
    {
        if (raw is null) return null;
        if (raw.Length <= 7 && decimal.TryParse(raw, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var value) &&
            value is >= 0.01m and <= RepMaxEstimate.MaxWeight && value.Scale <= 2)
            return value;

        ModelState.AddModelError(field, "Enter 0.01 to 2500 with up to two decimal places, like 82.5.");
        return null;
    }
}

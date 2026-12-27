using System.Globalization;
using GymCalculator.BLL.Services;
using static GymRanker.BLL.CalculatorConstants;
using GymRanker.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymRanker.Presentation.Controllers;

[ExpiredForm]
public class RepMaxController : Controller
{
    [AcceptVerbs("GET", "HEAD", Route = RepMaxPath, Name = "RepMax")]
    public IActionResult Index() => View(new RepMaxForm { Unit = Kilograms });

    [HttpPost(RepMaxPath)]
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
        if (raw.Length <= SetWeightMaxLength && decimal.TryParse(raw, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out var value) &&
            value is >= MinSetWeight and <= MaxSetWeight && value.Scale <= SetWeightDecimals)
            return value;

        ModelState.AddModelError(field, FormattableString.Invariant(
            $"Enter {MinSetWeight} to {MaxSetWeight} with up to {SetWeightDecimals} decimal places, like 82.5."));
        return null;
    }
}

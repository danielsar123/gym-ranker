using GymCalculator.BLL.Services;
using GymRanker.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymRanker.Presentation.Controllers;

[ExpiredForm]
public class MilitaryController(MilitaryComparison military) : Controller
{
    [AcceptVerbs("GET", "HEAD", Route = "/military-fitness-calculator", Name = "Military")]
    public IActionResult Index() => View(new MilitaryForm { Table = "M" });

    [HttpPost("/military-fitness-calculator")]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Compare([FromForm] MilitaryForm form, [FromForm] bool example = false)
    {
        ViewData["NoIndex"] = true;
        if (example)
        {
            ModelState.Clear();
            ViewData["Example"] = true;
            form = new MilitaryForm
            {
                Table = "M",
                Stats = new()
                {
                    ["run2"] = "10:20", ["run24"] = "11:50", ["mile"] = "12:05",
                    ["plank"] = "1:15", ["plankES"] = "0:55", ["pull"] = "6", ["pushNZ"] = "18", ["pushES"] = "11",
                    ["throw"] = "3.30", ["thigh"] = "78", ["swim"] = "1:36"
                }
            };
        }
        var values = new Dictionary<string, decimal>();
        foreach (var movement in military.Reference.Movements)
        {
            var input = form.Stats.GetValueOrDefault(movement.Key);
            if (string.IsNullOrWhiteSpace(input)) continue;
            if (MilitaryComparison.TryRead(movement, input, out var value))
                values.Add(movement.Key, value);
            else
                ModelState.AddModelError($"Stats[{movement.Key}]", movement.Unit switch
                {
                    "time" => "Use m:ss or mm:ss above zero.",
                    "hold" => "Use m:ss or mm:ss.",
                    "reps" => "Enter 0 to 999 whole reps.",
                    "seconds" => "Enter seconds from 0.1 to 999.99.",
                    _ => "Enter 0 to 999.99."
                });
        }
        if (ModelState.IsValid && values.Count == 0)
            ModelState.AddModelError("", "Enter at least one result to compare.");
        if (ModelState.IsValid)
            form.Results = military.Compare(form.Table!, values);
        return View("Index", form);
    }
}

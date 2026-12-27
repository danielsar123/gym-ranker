using GymCalculator.BLL.Services;
using GymRanker.BLL;
using GymRanker.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymRanker.Presentation.Controllers;

[ExpiredForm]
public class GripController(GripReference grip) : Controller
{
    [AcceptVerbs("GET", "HEAD", Route = CalculatorConstants.GripPath, Name = "Grip")]
    public IActionResult Index() => View(new GripForm { Unit = CalculatorConstants.Kilograms });

    [HttpPost(CalculatorConstants.GripPath)]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Compare([FromForm] GripForm form)
    {
        ViewData["NoIndex"] = true;
        if (ModelState.IsValid)
        {
            form.Result = grip.Compare(form.Sex!, form.AgeBand!.Value, form.Left!.Value,
                form.Right!.Value, form.Unit!);
            if (form.Result is null)
                ModelState.AddModelError(nameof(form.AgeBand), "Choose one of the listed age groups.");
        }
        return View("Index", form);
    }
}

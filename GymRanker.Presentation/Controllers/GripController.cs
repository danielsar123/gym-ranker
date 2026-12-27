using GymCalculator.BLL.Services;
using GymRanker.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymRanker.Presentation.Controllers;

[ExpiredForm]
public class GripController(GripReference grip) : Controller
{
    [AcceptVerbs("GET", "HEAD", Route = "/grip-strength", Name = "Grip")]
    public IActionResult Index() => View(new GripForm { Unit = "kg" });

    [HttpPost("/grip-strength")]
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

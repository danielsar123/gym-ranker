using GymCalculator.BLL.Services;
using GymRanker.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymRanker.Presentation.Controllers;

[ExpiredForm]
public class RepetitionsController(RepetitionBenchmarks benchmarks) : Controller
{
    [AcceptVerbs("GET", "HEAD", Route = "/push-up-pull-up-calculator", Name = "Repetitions")]
    public IActionResult Index() => View(new RepetitionForm());

    [AcceptVerbs("GET", "HEAD", Route = "/push-up-pull-up-calculator/recruits", Name = "Recruits")]
    public IActionResult Recruits() => View("Index", new RepetitionForm { Study = true });

    [HttpPost("/push-up-pull-up-calculator")]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Score([FromForm] RepetitionForm form) => Compare(form, false);

    [HttpPost("/push-up-pull-up-calculator/recruits")]
    [ValidateAntiForgeryToken]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public IActionResult Benchmark([FromForm] RepetitionForm form) => Compare(form, true);

    private IActionResult Compare(RepetitionForm form, bool study)
    {
        ViewData["NoIndex"] = true;
        form.Study = study;
        if (form.Push is null && form.Pull is null)
            ModelState.AddModelError("", "Enter at least one result. Zero is a valid count.");
        var pft = benchmarks.Marines.SingleOrDefault(x => x.Table == form.Group && x.Start == form.Age);
        if (!study && (form.Age is null || (form.Group is "M" or "F" && pft is null)))
            ModelState.AddModelError(nameof(form.Age), "Choose a listed age group.");

        if (ModelState.IsValid)
        {
            if (study) form.Recruit = benchmarks.Recruits.Single(x => x.Sex == form.Group);
            else form.Pft = pft;
        }
        return View("Index", form);
    }
}

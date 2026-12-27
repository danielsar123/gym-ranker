using GymCalculator.BLL.Services;
using GymRanker.BLL;
using Microsoft.AspNetCore.Mvc;

namespace GymCalculator.Presentation.Controllers
{
    public class MethodologyController : Controller
    {
        private readonly PrecomputedStats _stats;

        public MethodologyController(PrecomputedStats stats)
        {
            _stats = stats;
        }

        [AcceptVerbs("GET", "HEAD", Route = CalculatorConstants.MethodologyPath, Name = "Methodology")]
        public IActionResult Index()
        {
            return View(_stats.Manifest);
        }
    }
}

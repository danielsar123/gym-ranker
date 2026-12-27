using GymCalculator.BLL.Services;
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

        [HttpGet("/methodology", Name = "Methodology")]
        public IActionResult Index()
        {
            return View(_stats.Manifest);
        }
    }
}

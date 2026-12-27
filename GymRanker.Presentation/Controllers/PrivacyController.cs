using GymRanker.BLL;
using Microsoft.AspNetCore.Mvc;

namespace GymCalculator.Presentation.Controllers
{
    public class PrivacyController : Controller
    {
        [AcceptVerbs("GET", "HEAD", Route = CalculatorConstants.PrivacyPath, Name = "PrivacyNotice")]
        public IActionResult Index()
        {
            return View();
        }
    }
}

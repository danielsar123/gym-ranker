using Microsoft.AspNetCore.Mvc;

namespace GymCalculator.Presentation.Controllers
{
    public class PrivacyController : Controller
    {
        [HttpGet("/privacy", Name = "PrivacyNotice")]
        public IActionResult Index()
        {
            return View();
        }
    }
}

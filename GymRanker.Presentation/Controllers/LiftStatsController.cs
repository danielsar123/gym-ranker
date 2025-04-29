using GymRanker.BLL.Services;
using GymRanker.BLL.Utils;
using GymRanker.Presentation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Threading.Tasks;

namespace GymRanker.Presentation.Controllers
{
    public class LiftStatsController : Controller
    {
        private readonly LiftAnalysisService _service;

        public LiftStatsController(LiftAnalysisService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var allLifts = await _service.GetAllLiftsAsync();
            return View(allLifts);
        }
        // GET: /LiftStats/Index?page=1
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 20; // number of records per page
            var allLifters = await _service.GetAllLiftsAsync();
            var lifters =  allLifters.OrderBy(l => l.Id) // Adjust ordering as needed
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // If this is an Ajax request, return a partial view
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_LiftStatsPartial", lifters);
            }

            return View(lifters);
        }


        [HttpPost]
        public async Task<IActionResult> Percentile([FromForm] LifterProfileDto dto)
        {
            var weightClass = WeightClassHelper.Bucket((decimal)dto.BodyweightKg);
            var percentile = await _service.GetUserPercentileAsync(
                (decimal)dto.TotalKg, dto.Sex, weightClass);

            var classes = new[]
              { "59kg","66kg","74kg","83kg","93kg","105kg","120kg","120+kg" };

            var avgDict = await _service.GetAverageTotalByClassAsync(dto.Sex);
            var avgData = classes.Select(c => avgDict[c]).ToList();

            var userPoint = classes
              .Select(c => c == weightClass ? dto.TotalKg : (decimal?)null)
              .ToList();

            string avgLabel = string.IsNullOrEmpty(dto.Sex)
              ? "All Lifters Avg"
              : (dto.Sex == "M" ? "Male Avg" : "Female Avg");

            ViewBag.WeightClasses = JsonSerializer.Serialize(classes);
            ViewBag.AvgData = JsonSerializer.Serialize(avgData);
            ViewBag.UserPoint = JsonSerializer.Serialize(userPoint);
            ViewBag.AvgLabel = avgLabel;

            ViewBag.WeightClass = weightClass;
            ViewBag.TotalKg = dto.TotalKg;
            ViewBag.Percentile = percentile;

            return View("Result");
        }

        [HttpGet("LiftStats/Percentile")]
        public async Task<IActionResult> PercentileFromQuery([FromQuery] LifterProfileDto dto)
        {
            var weightClass = WeightClassHelper.Bucket((decimal)dto.BodyweightKg);
            var percentile = await _service.GetUserPercentileAsync(
                (decimal)dto.TotalKg, dto.Sex, weightClass);

            var classes = new[]
              { "59kg","66kg","74kg","83kg","93kg","105kg","120kg","120+kg" };

            var avgDict = await _service.GetAverageTotalByClassAsync(dto.Sex);
            var avgData = classes.Select(c => avgDict[c]).ToList();

            var userPoint = classes
              .Select(c => c == weightClass ? dto.TotalKg : (decimal?)null)
              .ToList();

            string avgLabel = string.IsNullOrEmpty(dto.Sex)
              ? "All Lifters Avg"
              : (dto.Sex == "M" ? "Male Avg" : "Female Avg");

            ViewBag.WeightClasses = JsonSerializer.Serialize(classes);
            ViewBag.AvgData = JsonSerializer.Serialize(avgData);
            ViewBag.UserPoint = JsonSerializer.Serialize(userPoint);
            ViewBag.AvgLabel = avgLabel;

            ViewBag.WeightClass = weightClass;
            ViewBag.TotalKg = dto.TotalKg;
            ViewBag.Percentile = percentile;

            return View("Result");
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create([FromForm] LifterProfileDto dto)
        {

            return RedirectToAction("PercentileFromQuery", new
            {
                Sex = dto.Sex,
                BodyweightKg = dto.BodyweightKg,
                SquatKg = dto.SquatKg,
                BenchKg = dto.BenchKg,
                DeadliftKg = dto.DeadliftKg
            });
        }
    }
}

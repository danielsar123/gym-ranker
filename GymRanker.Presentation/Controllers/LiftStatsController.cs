using GymCalculator.BLL.Services;
using GymRanker.BLL.Utils;
using GymRanker.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymCalculator.Presentation.Controllers
{
    public class LiftStatsController : Controller
    {
        private readonly LiftAnalysisService _service;
        private readonly ILogger<LiftStatsController> _logger;

        public LiftStatsController(LiftAnalysisService service, ILogger<LiftStatsController> logger )
        {
            _service = service;
            _logger = logger;
        }

        // -----------------------------
        // 1. INITIAL FORM LOAD
        // -----------------------------
        [AcceptVerbs("GET", "HEAD")]
        public IActionResult Create()
        {
            return View(new PercentileFormViewModel
            {
                Mode = "Global",
                Unit = "kg",
                Tested = "Tested",
                Equipment = "All",
                GlobalMetric = "Wilks"
            });
        }

        [AcceptVerbs("GET", "HEAD", Route = "/bench-press-percentile-calculator", Name = "BenchPercentile")]
        public IActionResult BenchPress([FromServices] LiftStandards standards) => Guide(LiftGuide.Bench, standards);

        [AcceptVerbs("GET", "HEAD", Route = "/squat-percentile-calculator", Name = "SquatPercentile")]
        public IActionResult Squat([FromServices] LiftStandards standards) => Guide(LiftGuide.Squat, standards);

        [AcceptVerbs("GET", "HEAD", Route = "/deadlift-percentile-calculator", Name = "DeadliftPercentile")]
        public IActionResult Deadlift([FromServices] LiftStandards standards) => Guide(LiftGuide.Deadlift, standards);

        private IActionResult Guide(LiftGuide lift, LiftStandards standards)
        {
            try
            {
                return View("LiftGuide", new LiftPage(lift, standards.For(lift.Key)));
            }
            catch (Exception error) when (error is IOException or InvalidDataException or System.Text.Json.JsonException or UnauthorizedAccessException)
            {
                _logger.LogError(error, "Standards unavailable for {Lift}", lift.Key);
                Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                Response.Headers.CacheControl = "no-store";
                return View("ReferenceUnavailable");
            }
        }

        // -----------------------------
        // 2. GLOBAL CALCULATION
        // -----------------------------
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult GlobalPercentile([FromQuery] GlobalProfileDto dto)
        {
            _logger.LogInformation("Global percentile requested.");

            if (!ModelState.IsValid)
            {
                return View("Create", BuildGlobalFormVm(dto));
            }

            var ageClass = AgeClassHelper.ToAgeClass(dto.Age!.Value);
            var result = _service.ComputeGlobal(ageClass, dto.Sex, dto.GlobalMetric, (double)dto.GlobalValue!.Value);

            bool hasReliableData = result.HasReliableData;
            var vm = new PercentileResultViewModel
            {
                HasReliablePercentileData = hasReliableData,
                NoDataMessage = hasReliableData
                     ? null
                     : "We don’t currently have enough data in this category to calculate an accurate percentile.",
                AgeClass = ageClass,
                Sex = dto.Sex,
                Percentile = result.Percentile,
                SampleCount = result.SampleCount,
                GlobalMetric = dto.GlobalMetric,
                SeriesValues = result.Values,
                SeriesPcts = result.Pcts,
                UserX = (double)dto.GlobalValue.Value,
                XLabel = dto.GlobalMetric
            };

            return View("Result", vm);
        }

        // -----------------------------
        // 3. SPECIFIC CALCULATION
        // -----------------------------
        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult SpecificPercentile([FromQuery] SpecificProfileDto dto)
        {
            _logger.LogInformation("Specific percentile requested.");

            if (!ModelState.IsValid)
            {
                return View("Create", BuildSpecificFormVm(dto));
            }

            var ageClass = AgeClassHelper.ToAgeClass(dto.Age!.Value);
            var unitsPerKg = dto.Unit == "lb" ? WeightClassHelper.LbPerKg : 1m;
            var bwKg = dto.Bodyweight!.Value / unitsPerKg;
            var liftKg = dto.LiftValue!.Value / unitsPerKg;

            var weightClass = WeightClassHelper.Bucket(bwKg, dto.Sex, "kg");
            var weightClassLabel = WeightClassHelper.RangeLabel(bwKg, dto.Sex, dto.Unit);

            var result = _service.ComputeLift(
                ageClass, dto.Sex, weightClass, dto.Tested, dto.Equipment, dto.Lift, (double)liftKg);

            bool hasReliableData = result.HasReliableData;

            var vm = new PercentileResultViewModel
            {
                HasReliablePercentileData = hasReliableData,
                NoDataMessage = hasReliableData
                     ? null
                     : "We don’t currently have enough data in this category to calculate an accurate percentile.",
                AgeClass = ageClass,
                Sex = dto.Sex,
                Percentile = result.Percentile,
                SampleCount = result.SampleCount,
                Lift = dto.Lift,
                LiftTargets = LiftTargetCalculator.BuildTargets(result, dto.LiftValue.Value, dto.Unit),
                WeightClassLabel = weightClassLabel,
                Tested = dto.Tested,
                Equipment = dto.Equipment,
                SeriesValues = result.Values,
                SeriesPcts = result.Pcts,
                UserX = (double)liftKg,
                XUnit = dto.Unit,
                XLabel = $"{dto.Lift} ({dto.Unit})"
            };

            return View("Result", vm);
        }

        // -----------------------------
        // PRIVATE HELPERS (For state preservation on failure)
        // -----------------------------

        private static PercentileFormViewModel BuildGlobalFormVm(GlobalProfileDto dto) => new()
        {
            Mode = "Global",
            Sex = dto.Sex,
            Age = dto.Age,
            GlobalMetric = dto.GlobalMetric,
            GlobalValue = dto.GlobalValue,
            Unit = "kg",          // Preserved defaults for hidden section
            Tested = "Tested",
            Equipment = "All"
        };

        private static PercentileFormViewModel BuildSpecificFormVm(SpecificProfileDto dto) => new()
        {
            Mode = "Specific",
            Sex = dto.Sex,
            Age = dto.Age,
            Unit = dto.Unit,
            Bodyweight = dto.Bodyweight,
            Lift = dto.Lift,
            LiftValue = dto.LiftValue,
            Tested = dto.Tested,
            Equipment = dto.Equipment,
            GlobalMetric = "Wilks" // Preserved default for hidden section
        };
    }
}

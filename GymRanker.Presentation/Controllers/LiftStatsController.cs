// GymCalculator.Presentation/Controllers/LiftStatsController.cs
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using GymCalculator.BLL.Services;
using GymRanker.BLL.Utils;                 // AgeClassHelper, WeightClassHelper
using GymRanker.Presentation.Models;       // LifterProfileDto

namespace GymCalculator.Presentation.Controllers
{
    public class LiftStatsController : Controller
    {
        private readonly LiftAnalysisService _service;

        public LiftStatsController(LiftAnalysisService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Create() => View(new LifterProfileDto());

        [HttpPost]
        public async Task<IActionResult> Percentile([FromForm] LifterProfileDto dto)
        {
            // 1) Age class
            var ageClass = dto.Age.HasValue ? AgeClassHelper.ToAgeClass(dto.Age.Value) : "23-34";

            // 2) Unit handling (local conversions; do NOT mutate dto)
            const decimal LbPerKg = 2.20462m;
            bool inLb = string.Equals(dto.Unit, "lb", System.StringComparison.OrdinalIgnoreCase);

            if (string.Equals(dto.Mode, "Global", System.StringComparison.OrdinalIgnoreCase))
            {
                // -------- Global mode (Wilks/Dots) --------
                if (!dto.GlobalValue.HasValue)
                    return BadRequest("Provide a Wilks/Dots value.");

                var result = _service.ComputeGlobal(
                    ageClass, dto.Sex ?? "M", dto.GlobalMetric, (double)dto.GlobalValue!.Value);

                // Sentence data
                ViewBag.Percentile = result.Percentile;
                ViewBag.AgeClass = ageClass;
                ViewBag.Sex = dto.Sex;
                ViewBag.GlobalMetric = dto.GlobalMetric;
                ViewBag.SampleCount = result.SampleCount;

                // Chart data (Wilks/Dots units as-is; no kg/lb conversion)
                if (result.Values is { Length: > 0 } && result.Pcts is { Length: > 0 })
                {
                    ViewBag.SeriesValues = System.Text.Json.JsonSerializer.Serialize(result.Values);
                    ViewBag.SeriesPcts = System.Text.Json.JsonSerializer.Serialize(result.Pcts);
                    ViewBag.UserX = (double)dto.GlobalValue!.Value;
                    ViewBag.XLabel = dto.GlobalMetric;
                }
            }
            else
            {
                // -------- Specific mode (Bench/Squat/Deadlift) --------
                // Require only Bodyweight and LiftValue
                if (!dto.BodyweightKg.HasValue || !dto.LiftValueKg.HasValue)
                    return BadRequest("Provide bodyweight and the lift value.");

                // Convert to kg (locally)
                var bwKg = inLb ? dto.BodyweightKg!.Value / LbPerKg : dto.BodyweightKg!.Value;
                var liftKg = inLb ? dto.LiftValueKg!.Value / LbPerKg : dto.LiftValueKg!.Value;

                // Weight class labels
                var wcDisplayKg = WeightClassHelper.Bucket(bwKg, dto.Sex, "kg");          // for lookups
                var wcRangeLabel = WeightClassHelper.RangeLabel(bwKg, dto.Sex, dto.Unit);  // for UI

                var result = _service.ComputeLift(
                    ageClass, dto.Sex ?? "M", wcDisplayKg, dto.Tested, dto.Equipment, dto.Lift, (double)liftKg);

                // Sentence data
                ViewBag.Percentile = result.Percentile;
                ViewBag.Lift = dto.Lift;               // "Bench" | "Squat" | "Deadlift"
                ViewBag.WcDisplayLabel = wcRangeLabel;           // e.g., "66–74 kg" / "145–163 lb"
                ViewBag.AgeClass = ageClass;
                ViewBag.Sex = dto.Sex;
                ViewBag.Tested = dto.Tested;
                ViewBag.Equipment = dto.Equipment;
                ViewBag.SampleCount = result.SampleCount;     // category Count from JSON

                // Chart data (pass KG; view converts to lb if needed)
                if (result.Values is { Length: > 0 } && result.Pcts is { Length: > 0 })
                {
                    ViewBag.SeriesValues = System.Text.Json.JsonSerializer.Serialize(result.Values);
                    ViewBag.SeriesPcts = System.Text.Json.JsonSerializer.Serialize(result.Pcts);
                    ViewBag.UserX = (double)liftKg;
                    ViewBag.XUnit = dto.Unit;                     // "kg" or "lb" for X-axis conversion
                    ViewBag.XLabel = $"{dto.Lift} ({dto.Unit})";
                }
            }

            return View("Result");
        }
    }
}

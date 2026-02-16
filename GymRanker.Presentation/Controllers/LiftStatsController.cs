// GymCalculator.Presentation/Controllers/LiftStatsController.cs
using GymCalculator.BLL.Services;
using GymRanker.BLL.Utils;                 // AgeClassHelper, WeightClassHelper
using GymRanker.Presentation.Models;       // LifterProfileDto
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using System.Threading.Tasks;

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
        public IActionResult Create()
        {
            Response.Headers["Cache-Control"] = "no-store";
            return View(new LifterProfileDto { Mode = "Global" });
        }


        [HttpPost]
        public async Task<IActionResult> Percentile([FromForm] LifterProfileDto dto)
        {
            var ageClass = dto.Age.HasValue
                ? AgeClassHelper.ToAgeClass(dto.Age.Value)
                : "23-34";

            const decimal LbPerKg = 2.20462m;
            bool inLb = string.Equals(dto.Unit, "lb", System.StringComparison.OrdinalIgnoreCase);

            var vm = new PercentileResultViewModel
            {
                AgeClass = ageClass,
                Sex = dto.Sex
            };

            if (string.Equals(dto.Mode, "Global", System.StringComparison.OrdinalIgnoreCase))
            {
                if (!dto.GlobalValue.HasValue)
                    return BadRequest("Provide a Wilks/Dots value.");

                var result = _service.ComputeGlobal(
                    ageClass, dto.Sex ?? "M", dto.GlobalMetric, (double)dto.GlobalValue.Value);

                vm.Percentile = result.Percentile;
                vm.SampleCount = result.SampleCount;
                vm.GlobalMetric = dto.GlobalMetric;
                vm.SeriesValues = result.Values;
                vm.SeriesPcts = result.Pcts;
                vm.UserX = (double)dto.GlobalValue.Value;
                vm.XLabel = dto.GlobalMetric;
            }
            else
            {
                if (!dto.BodyweightKg.HasValue || !dto.LiftValueKg.HasValue)
                    return BadRequest("Provide bodyweight and the lift value.");

                var bwKg = inLb ? dto.BodyweightKg.Value / LbPerKg : dto.BodyweightKg.Value;
                var liftKg = inLb ? dto.LiftValueKg.Value / LbPerKg : dto.LiftValueKg.Value;

                var wcDisplayKg = WeightClassHelper.Bucket(bwKg, dto.Sex, "kg");
                var wcRangeLabel = WeightClassHelper.RangeLabel(bwKg, dto.Sex, dto.Unit);

                var result = _service.ComputeLift(
                    ageClass, dto.Sex ?? "M", wcDisplayKg,
                    dto.Tested, dto.Equipment, dto.Lift, (double)liftKg);

                vm.Percentile = result.Percentile;
                vm.SampleCount = result.SampleCount;
                vm.Lift = dto.Lift;
                vm.WeightClassLabel = wcRangeLabel;
                vm.Tested = dto.Tested;
                vm.Equipment = dto.Equipment;
                vm.SeriesValues = result.Values;
                vm.SeriesPcts = result.Pcts;
                vm.UserX = (double)liftKg;
                vm.XUnit = dto.Unit;
                vm.XLabel = $"{dto.Lift} ({dto.Unit})";
            }

            TempData["ResultModel"] = JsonSerializer.Serialize(vm);
            return RedirectToAction("Result");

        }

        [HttpGet]
        public IActionResult Result()
        {
            if (TempData["ResultModel"] is not string json)
                return RedirectToAction("Create");

            var model = JsonSerializer.Deserialize<PercentileResultViewModel>(json);
            return View(model);
        }

    }
}

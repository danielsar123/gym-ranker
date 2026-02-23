using GymCalculator.BLL.Services;
using GymRanker.BLL.Utils;
using GymRanker.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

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
            return View(new PercentileFormViewModel
            {
                Mode = "Global",
                Unit = "kg",
                Tested = "Tested",
                Equipment = "All",
                GlobalMetric = "Wilks"
            });
        }

        // -----------------------------
        // GLOBAL
        // -----------------------------
        [HttpPost]
        public IActionResult GlobalPercentile(GlobalProfileDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", new PercentileFormViewModel
                {
                    Mode = "Global"
                });
            }

            var ageClass = AgeClassHelper.ToAgeClass(dto.Age!.Value);

            var result = _service.ComputeGlobal(
                ageClass,
                dto.Sex,
                dto.GlobalMetric,
                (double)dto.GlobalValue!.Value);

            var vm = new PercentileResultViewModel
            {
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
        // SPECIFIC
        // -----------------------------
        [HttpPost]
        public IActionResult SpecificPercentile(SpecificProfileDto dto)
        {
            if (!ModelState.IsValid)
            {
            return View("Create", new PercentileFormViewModel
            {
                Mode = "Specific",
                Sex = dto.Sex,
                Age = dto.Age,
                Unit = dto.Unit,
                BodyweightKg = dto.BodyweightKg,
                Lift = dto.Lift,
                LiftValueKg = dto.LiftValueKg,
                Tested = dto.Tested,
                Equipment = dto.Equipment
            });
        }

        const decimal LbPerKg = 2.20462m;

            var ageClass = AgeClassHelper.ToAgeClass(dto.Age!.Value);
            bool inLb = dto.Unit.Equals("lb", StringComparison.OrdinalIgnoreCase);

            var bwKg = inLb ? dto.BodyweightKg!.Value / LbPerKg : dto.BodyweightKg!.Value;
            var liftKg = inLb ? dto.LiftValueKg!.Value / LbPerKg : dto.LiftValueKg!.Value;

            var wcDisplayKg = WeightClassHelper.Bucket(bwKg, dto.Sex, "kg");
            var wcRangeLabel = WeightClassHelper.RangeLabel(bwKg, dto.Sex, dto.Unit);

            var result = _service.ComputeLift(
                ageClass,
                dto.Sex,
                wcDisplayKg,
                dto.Tested,
                dto.Equipment,
                dto.Lift,
                (double)liftKg);

            var vm = new PercentileResultViewModel
            {
                AgeClass = ageClass,
                Sex = dto.Sex,
                Percentile = result.Percentile,
                SampleCount = result.SampleCount,
                Lift = dto.Lift,
                WeightClassLabel = wcRangeLabel,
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
    }
}

using System;
using GymCalculator.BLL.Services;
using GymRanker.BLL.Utils;
using GymRanker.Presentation.Models;
using Microsoft.AspNetCore.Mvc;

namespace GymCalculator.Presentation.Controllers
{
    public class LiftStatsController : Controller
    {
        private readonly LiftAnalysisService _service;
        private const decimal LbPerKg = 2.20462m;

        public LiftStatsController(LiftAnalysisService service)
        {
            _service = service;
        }

        // -----------------------------
        // 1. INITIAL FORM LOAD
        // -----------------------------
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
        // 2. GLOBAL CALCULATION
        // -----------------------------
        [HttpGet]
        public IActionResult GlobalPercentile([FromQuery] GlobalProfileDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", BuildGlobalFormVm(dto));
            }

            var ageClass = AgeClassHelper.ToAgeClass(dto.Age!.Value);
            var result = _service.ComputeGlobal(ageClass, dto.Sex, dto.GlobalMetric, (double)dto.GlobalValue!.Value);
            bool hasReliableData =
                result.Values != null &&
                result.Pcts != null &&
                result.Values.Any() &&
                result.Pcts.Any() &&
                result.SampleCount >= 30;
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
        public IActionResult SpecificPercentile([FromQuery] SpecificProfileDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View("Create", BuildSpecificFormVm(dto));
            }

            var ageClass = AgeClassHelper.ToAgeClass(dto.Age!.Value);
            var inLb = dto.Unit.Equals("lb", StringComparison.OrdinalIgnoreCase);

            var bwKg = inLb ? dto.Bodyweight!.Value / LbPerKg : dto.Bodyweight!.Value;
            var liftKg = inLb ? dto.LiftValue!.Value / LbPerKg : dto.LiftValue!.Value;

            var weightClass = WeightClassHelper.Bucket(bwKg, dto.Sex, "kg");
            var weightClassLabel = WeightClassHelper.RangeLabel(bwKg, dto.Sex, dto.Unit);

            var result = _service.ComputeLift(
                ageClass, dto.Sex, weightClass, dto.Tested, dto.Equipment, dto.Lift, (double)liftKg);

            bool hasReliableData =
                result.Values != null &&
                result.Pcts != null &&
                result.Values.Any() &&
                result.Pcts.Any() &&
                result.SampleCount >= 30;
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
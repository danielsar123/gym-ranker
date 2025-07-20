using GymRanker.BLL.Services;
using GymRanker.BLL.Utils;
using GymRanker.Presentation.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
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

        // GET: show the form
        [HttpGet]
        public IActionResult Create()
            => View(new LifterProfileDto());

        // POST: calculate and render the results
        [HttpPost]
        public async Task<IActionResult> Percentile([FromForm] LifterProfileDto dto)
        {
            // 1) Normalize inputs into kilograms
            if (dto.Unit == "lb")
            {
                const decimal factor = 2.20462m;
                dto.BodyweightKg /= factor;
                dto.SquatKg /= factor;
                dto.BenchKg /= factor;
                dto.DeadliftKg /= factor;
            }

            // 2) Compute the raw  bucket in kg
            var rawClassKg = WeightClassHelper.Bucket(dto.BodyweightKg!.Value, dto.Sex);

            // 3) Turn that into a display label (kg or lb)
            string displayClass;
            if (dto.Unit == "lb")
            {
                bool isPlus = rawClassKg.EndsWith("+kg");
                var numberPart = rawClassKg.Replace("kg", "").Replace("+", "");
                var kgValue = decimal.Parse(numberPart);
                var lbInt = (int)Math.Round(kgValue * 2.20462m);
                displayClass = isPlus ? $"{lbInt}+lb" : $"{lbInt}lb";
            }
            else
            {
                displayClass = rawClassKg;
            }

            // 4) Run analysis in kg
            var percentile = await _service.GetUserPercentileAsync(
                dto.TotalKg!.Value, dto.Sex, rawClassKg);
            var avgDict = await _service.GetAverageTotalByClassAsync(dto.Sex);

            // 5) Select the correct bucket list for this sex
            var maleClasses = new[] { "59kg", "66kg", "74kg", "83kg", "93kg", "105kg", "120kg", "120+kg" };
            var femaleClasses = new[] { "47kg", "52kg", "57kg", "63kg", "72kg", "84kg", "84+kg" };
            var bucketClasses = dto.Sex == "F" ? femaleClasses : maleClasses;

            // 6) Build display labels in the chosen unit
            var displayClasses = bucketClasses
                .Select(c => dto.Unit == "lb"
                    ? ConvertBucketToLbLabel(c)
                    : c)
                .ToArray();

            // 7) Build avgData in the same order
            var avgData = bucketClasses
                .Select(c =>
                    dto.Unit == "lb"
                        ? (avgDict[c] * (double)2.20462m)
                        : (double)avgDict[c]
                )
                .ToList();

            // 8) Build userPoint in the same order
            var userPoint = bucketClasses
                .Select(c => c == rawClassKg
                    ? (double?)(dto.Unit == "lb"
                        ? dto.TotalKg * 2.20462m
                        : dto.TotalKg)
                    : null)
                .ToList();

            // 9) Pass everything into ViewBag
            ViewBag.WeightClass = displayClass;
            ViewBag.Unit = dto.Unit;
            ViewBag.Percentile = percentile;
            ViewBag.WeightClasses = JsonSerializer.Serialize(displayClasses);
            ViewBag.AvgData = JsonSerializer.Serialize(avgData);
            ViewBag.UserPoint = JsonSerializer.Serialize(userPoint);
            ViewBag.AvgLabel = string.IsNullOrEmpty(dto.Sex)
                                        ? "All Lifters Avg"
                                        : dto.Sex == "M"
                                            ? "Male Avg"
                                            : "Female Avg";

            return View("Result");
        }

        // Helper to turn "93kg" → "205lb", or "84+kg" → "185+lb"
        private static string ConvertBucketToLbLabel(string kgClass)
        {
            bool isPlus = kgClass.EndsWith("+kg");
            var num = decimal.Parse(kgClass.Replace("kg", "").Replace("+", ""));
            var lbInt = (int)Math.Round(num * 2.20462m);
            return isPlus ? $"{lbInt}+lb" : $"{lbInt}lb";
        }
    }
}

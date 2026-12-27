using System.ComponentModel.DataAnnotations;
using GymRanker.BLL;

namespace GymRanker.Presentation.Models
{
    public class GlobalProfileDto : BaseProfileDto
    {
        [Display(Name = "Global Metric")]
        [Required]
        [RegularExpression(CalculatorConstants.GlobalMetricPattern)]
        public string GlobalMetric { get; set; } = "Wilks";

        [Display(Name = "Your Score")]
        [Required]
        [Range(typeof(decimal), CalculatorConstants.MinScore, CalculatorConstants.MaxScore,
            ParseLimitsInInvariantCulture = true, ErrorMessage = "Please enter a score between {1} and {2}.")]
        public decimal? GlobalValue { get; set; }
    }
}

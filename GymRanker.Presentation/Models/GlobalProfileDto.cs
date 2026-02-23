using System.ComponentModel.DataAnnotations;

namespace GymRanker.Presentation.Models
{
    public class GlobalProfileDto : BaseProfileDto
    {
        [Display(Name = "Global Metric")]
        [Required]
        [RegularExpression("Wilks|Dots")]
        public string GlobalMetric { get; set; } = "Wilks";

        [Display(Name = "Your Score")]
        [Required]
        [Range(50, 900)]
        public decimal? GlobalValue { get; set; }
    }
}

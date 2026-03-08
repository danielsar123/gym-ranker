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
        [Range(typeof(decimal), "40", "900", ErrorMessage = "Please enter a score between 40 and 900.")]
        public decimal? GlobalValue { get; set; }
    }
}

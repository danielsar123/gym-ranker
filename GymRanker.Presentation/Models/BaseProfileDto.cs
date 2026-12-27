using System.ComponentModel.DataAnnotations;
using GymRanker.BLL;

namespace GymRanker.Presentation.Models
{
    public abstract class BaseProfileDto
    {
        [Display(Name = "Sex")]
        [Required]
        [RegularExpression(CalculatorConstants.SexPattern)]
        public string Sex { get; set; } = null!;

        [Display(Name = "Age")]
        [Required]
        [Range(CalculatorConstants.MinAge, CalculatorConstants.MaxAge,
            ErrorMessage = "Please enter an age between {1} and {2}.")]
        public int? Age { get; set; }
    }

}

using System.ComponentModel.DataAnnotations;

namespace GymRanker.Presentation.Models
{
    public abstract class BaseProfileDto
    {
        [Display(Name = "Sex")]
        [Required]
        [RegularExpression("M|F")]
        public string Sex { get; set; } = null!;

        [Display(Name = "Age")]
        [Required]
        [Range(8, 100, ErrorMessage = "Please enter an age between 8 and 100.")]
        public int? Age { get; set; }
    }

}

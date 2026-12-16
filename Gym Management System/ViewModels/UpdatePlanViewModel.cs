using System.ComponentModel.DataAnnotations;

namespace Gym_Management_System.ViewModels;

public class UpdatePlanViewModel
{
    [Display(Name = "Plan name")]
    public string PlanName { get; set; } = null!;   

    [Required(ErrorMessage = "Description is required")]
    public string Description { get; set; } = null!;

    [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
    [Display(Name = "Duration")]
    public int DurationDays { get; set; }

    [Range(0.01, 10000, ErrorMessage = "Price must be greater than 0")]
    public decimal Price { get; set; }
}
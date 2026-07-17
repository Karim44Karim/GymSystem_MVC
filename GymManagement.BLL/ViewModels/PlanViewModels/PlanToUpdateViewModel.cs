using System.ComponentModel.DataAnnotations;

namespace GymManagement.BLL.ViewModels.PlanViewModels
{
    public class PlanToUpdateViewModel
    {
        public string? PlanName { get; set; }

        [Required(ErrorMessage = "Duration Is Required")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price Is Required")]
        [Range(1, 99999999, ErrorMessage = "Price must be greater than 0 and within a valid range")]
        public int Price { get; set; }

        [StringLength(200, ErrorMessage = "Description cannot exceed 200 characters")]
        public string? Description { get; set; }

        public bool IsActive { get; set; }

    }
}
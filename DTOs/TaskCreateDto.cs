using System.ComponentModel.DataAnnotations;

namespace EmployeeTaskAPI.DTOs
{
    public class TaskCreateDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Status is required.")]
        [RegularExpression("^(Pending|InProgress|Completed)$",
            ErrorMessage = "Status must be 'Pending', 'InProgress', or 'Completed'.")]
        public string Status { get; set; } = "Pending";
    }
}

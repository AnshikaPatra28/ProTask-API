//It ensures that when someone updates a task, they must provide the Id and can change the lifecycle Status:
using System;
using System.ComponentModel.DataAnnotations;

namespace ProTask.DTOs
{
    public class UpdateTaskDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Pending|InProgress|Completed)$", ErrorMessage = "Invalid lifecycle status.")]
        public string Status { get; set; } = "Pending";

        [Required]
        [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be Low, Medium, or High.")]
        public string Priority { get; set; } = "Medium";

        public DateTime? DueDate { get; set; }
    }
}
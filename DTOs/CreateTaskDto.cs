
//create this file. It isolates the bare minimum fields needed to initialize a task:
using System;
using System.ComponentModel.DataAnnotations;

namespace ProTask.DTOs
{
    public class CreateTaskDto
    {
        [Required(ErrorMessage = "Title is absolutely required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be Low, Medium, or High.")]
        public string Priority { get; set; } = "Medium";

        [Required(ErrorMessage = "AssignedToUserId is required for tracking.")]
        public string AssignedToUserId { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }
    }
}
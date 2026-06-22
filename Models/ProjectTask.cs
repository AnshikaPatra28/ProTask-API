using System;
using System.ComponentModel.DataAnnotations;

namespace ProTask.Models
{
    public class ProjectTask
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Status { get; set; } = "Pending"; // Pending, InProgress, Completed

        [Required]
        public string Priority { get; set; } = "Medium"; // Low, Medium, High

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? DueDate { get; set; }

        [Required]
        public string AssignedToUserId { get; set; } = string.Empty;
    }
}
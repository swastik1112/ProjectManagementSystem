using System.ComponentModel.DataAnnotations;

namespace ProjectManagementSystem.Models
{
    public class Taask
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;

        public string Status { get; set; } = "Pending"; // e.g., Pending, InProgress, Completed
    }
}
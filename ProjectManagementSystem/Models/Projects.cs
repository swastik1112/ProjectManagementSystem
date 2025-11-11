using System.ComponentModel.DataAnnotations;

namespace ProjectManagementSystem.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public ICollection<Taask> Tasks { get; set; } = new List<Taask>();
    }
}
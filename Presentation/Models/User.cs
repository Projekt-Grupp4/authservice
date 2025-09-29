using System.ComponentModel.DataAnnotations;

namespace Presentation.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required, EmailAddress, MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? UserName { get; set; }

        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsActive { get; internal set; }

        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        //public DateTime? UpdatedAt { get; set; }
    }
}
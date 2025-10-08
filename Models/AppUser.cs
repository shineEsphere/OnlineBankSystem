using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineBankSystem.Models
{
    [Table("Users")] // ensures mapping to the manual table we create
    public class AppUser
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Password { get; set; } = string.Empty;

        [MaxLength(200)]
        public string FullName { get; set; } = string.Empty;

 

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

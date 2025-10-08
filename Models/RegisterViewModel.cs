using System.ComponentModel.DataAnnotations;

namespace OnlineBankSystem.Models
{
    public class RegisterViewModel
    {
        [Required, MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), MinLength(6)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;
    }
}

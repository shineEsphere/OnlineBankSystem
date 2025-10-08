using System.ComponentModel.DataAnnotations;

namespace OnlineBankSystem.Models
{
    public class Payment
    {
        public int Id { get; set; }

        // Auto-generated
        public string PaymentId { get; set; } = string.Empty;

        [Required]
        public required string AccountHolder { get; set; }
        [Required]
        public required string Biller { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        [Required]
        public required string Status { get; set; }
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTO
{
    public class PaymentCreateRequest
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "OrderId must be a positive integer.")]
        public int OrderId { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }

        [StringLength(100, ErrorMessage = "Provider cannot exceed 100 characters.")]
        public string? Provider { get; set; }
    }

    public class PaymentUpdateRequest
    {
        [StringLength(50, ErrorMessage = "Status cannot exceed 50 characters.")]
        public string? Status { get; set; }

        [StringLength(100, ErrorMessage = "ProviderRef cannot exceed 100 characters.")]
        public string? ProviderRef { get; set; }
    }
    public class PaymentResponse
    {
        public int PaymentId { get; set; }

        public int OrderId { get; set; }

        public decimal Amount { get; set; }

        public string Provider { get; set; } = null!;

        public string? Status { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}

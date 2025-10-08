using System;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTO
{
    public class PaymentRequest
    {
        [Required(ErrorMessage = "Amount is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }   

        [Required(ErrorMessage = "OrderId is required.")]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Provider is required.")]
        public string Provider { get; set; } = null!;

        public string? ProviderRef { get; set; } 

        public string? Status { get; set; } 
    }

    public class PaymentResponse
    {
        public long PaymentId { get; set; } 

        [Required]
        public OrderResponse Order { get; set; } = null!; 

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }

        public string Provider { get; set; } = null!; 
        public string? ProviderRef { get; set; } 

        public string? Status { get; set; } 

        public DateTime? CreatedAt { get; set; } 
    }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTO
{
    public class CreatePaymentRequest
    {
        public int OrderId { get; set; }
        public decimal Amount { get; set; }
        public string? Provider { get; set; }
    }

    public class UpdatePaymentRequest
    {
        public string? Status { get; set; }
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

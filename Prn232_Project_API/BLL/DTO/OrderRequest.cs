using System;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTO
{
    public class OrderRequest
    {
        [Required(ErrorMessage = "ListingId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "ListingId must be greater than 0.")]
        public int ListingId { get; set; }

        [Required(ErrorMessage = "BuyerId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "BuyerId must be greater than 0.")]
        public int BuyerId { get; set; }

        [Required(ErrorMessage = "OrderAmount is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "OrderAmount must be greater than 0.")]
        public decimal OrderAmount { get; set; }

        [Required(ErrorMessage = "SellerId is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "SellerId must be greater than 0.")]
        public int SellerId { get; set; }
    }

    public class OrderResponse
    {
        public int OrderId { get; set; }

        public int ListingId { get; set; }

        public int BuyerId { get; set; }

        public string BuyerName { get; set; } = null!;

        public int SellerId { get; set; }
        public string SellerName { get; set; } = null!;

        [Range(0.01, double.MaxValue, ErrorMessage = "OrderAmount must be greater than 0.")]
        public decimal OrderAmount { get; set; }

        public string? OrderStatus { get; set; }

        public DateTime? CreatedAt { get; set; }
    }
}

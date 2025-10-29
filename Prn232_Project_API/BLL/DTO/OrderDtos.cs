using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTO
{
    public class OrderCreateRequest
    {
        public int ListingId { get; set; }
        public int BuyerId { get; set; }
        public int SellerId { get; set; }
        public decimal OrderAmount { get; set; }
    }

    public class OrderUpdateRequest
    {
        public string? OrderStatus { get; set; }
    }
    public class OrderResponse
    {
        public int OrderId { get; set; }
        public int ListingId { get; set; }
        public int BuyerId { get; set; }
        public int SellerId { get; set; }
        public decimal OrderAmount { get; set; }
        public string? OrderStatus { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}

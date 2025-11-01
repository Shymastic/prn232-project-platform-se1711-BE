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
        public required ListingInfoDto Listing { get; set; }
        public required MemberInfoDto Buyer { get; set; }
        public required MemberInfoDto Seller { get; set; } 
        public decimal OrderAmount { get; set; }
        public string? OrderStatus { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
    public class MemberInfoDto
    {
        public int MemberId { get; set; }
        public string? DisplayName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
    public class ListingInfoDto
    {
        public int ListingId { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ListingType { get; set; }
    }
}

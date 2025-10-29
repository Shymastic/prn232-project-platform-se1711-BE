// BLL/DTO/ListingCrudDtos.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTO.Listing
{
    public class ListingCreateRequest
    {
        [Required] public int CategoryId { get; set; }          // 1 = Battery, 2 = E-Bike (theo DB của bạn)
        [Required, MaxLength(300)] public string Title { get; set; } = default!;
        [MaxLength(1000)] public string? Description { get; set; }
        public int? Year { get; set; }
        [Range(0, double.MaxValue)] public decimal Price { get; set; }
        public string? ListingType { get; set; } = "fixed";      // hoặc "buy_now"
        public string? ListingStatus { get; set; } = "active";   // tạo chung (khác với 2 API chuyên biệt thì default "draft")

        // Images
        public string? PrimaryImageUrl { get; set; }
        public List<string>? ImageUrls { get; set; }

        // Optional subtype (Brand/Model dùng chung)
        public string? Brand { get; set; }
        public string? Model { get; set; }
    }

    public class ListingUpdateRequest
    {
        [MaxLength(300)] public string? Title { get; set; }
        [MaxLength(1000)] public string? Description { get; set; }
        public int? Year { get; set; }
        public decimal Price { get; set; }                        // nếu muốn nullable: đổi thành decimal?
        public string? ListingType { get; set; }
        public string? ListingStatus { get; set; }

        // Images (replace all if provided)
        public string? PrimaryImageUrl { get; set; }
        public List<string>? ImageUrls { get; set; }

        // Optional subtype
        public string? Brand { get; set; }
        public string? Model { get; set; }
    }
}

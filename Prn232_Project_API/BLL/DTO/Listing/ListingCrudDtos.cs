using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BLL.DTO.Listing
{
    public class ListingCreateRequest
    {
        [Required] public int CategoryId { get; set; }          // 1 = Battery, 2 = E-Bike
        [Required, MaxLength(300)] public string Title { get; set; } = default!;
        [MaxLength(1000)] public string? Description { get; set; }
        public int? Year { get; set; }
        [Range(0, double.MaxValue)] public decimal Price { get; set; }
        public string? ListingType { get; set; } = "fixed";
        public string? ListingStatus { get; set; } = "active";

        // Images
        public string? PrimaryImageUrl { get; set; }
        public List<string>? ImageUrls { get; set; }

        // Optional subtype (dùng chung)
        public string? Brand { get; set; }
        public string? Model { get; set; }
    }

    public class ListingUpdateRequest
    {
        [MaxLength(300)] public string? Title { get; set; }
        [MaxLength(1000)] public string? Description { get; set; }
        public int? Year { get; set; }
        public decimal Price { get; set; }                        // > 0 mới ghi như service đang xử lý
        public string? ListingType { get; set; }
        public string? ListingStatus { get; set; }

        // Images 
        public string? PrimaryImageUrl { get; set; }
        public List<string>? ImageUrls { get; set; }

        // ----- Sub-detail (áp dụng tuỳ loại hiện có) -----
        public string? Brand { get; set; }
        public string? Model { get; set; }
        public string? Condition { get; set; }     // dùng cho cả Battery/Ebike
        public decimal? WeightKg { get; set; }     // dùng cho cả Battery/Ebike

        // Battery-only
        public decimal? Voltage { get; set; }
        public int? CapacityWh { get; set; }
        public int? AgeYears { get; set; }

        // Ebike-only
        public int? MotorPowerW { get; set; }
        public decimal? BatteryVoltage { get; set; }
        public int? RangeKm { get; set; }
        public string? FrameSize { get; set; }
        public int? MileageKm { get; set; }
        public int? YearOfManufacture { get; set; }
    }
}

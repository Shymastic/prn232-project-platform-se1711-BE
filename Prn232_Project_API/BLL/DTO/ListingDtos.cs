using System.ComponentModel.DataAnnotations;

namespace BLL.DTO;

public class ListingDto
{
    public int ListingId { get; set; }
    public int MemberId { get; set; }
    public int CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public string Title { get; set; } = default!;
    public string? Description { get; set; }
    public int? Year { get; set; }
    public decimal? Price { get; set; }
    public string? ListingType { get; set; }   // fixed / buy_now ...
    public string? ListingStatus { get; set; } // active / draft ...
    public DateTime? CreatedAt { get; set; }

    // Seller
    public string? SellerDisplayName { get; set; }
    public string? SellerEmail { get; set; }

    // Images
    public string? PrimaryImageUrl { get; set; }
    public List<string> ImageUrls { get; set; } = new();

    // Optional subtype fields (Battery/Ebike)
    public string? Brand { get; set; }
    public string? Model { get; set; }
}

public class ListingSearchRequest
{
    public string? Keyword { get; set; }
    public int? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? ListingType { get; set; }
    public string? ListingStatus { get; set; }
    public int? YearFrom { get; set; }
    public int? YearTo { get; set; }

    // paging + sort
    [Range(1, int.MaxValue)] public int Page { get; set; } = 1;
    [Range(1, 200)] public int PageSize { get; set; } = 12;
    public string? SortBy { get; set; } = "createdAt"; // createdAt|price|year|title
    public string? SortDir { get; set; } = "desc";     // asc|desc
}

public class ListingCreateRequest
{
    [Required] public int CategoryId { get; set; }
    [Required, MaxLength(300)] public string Title { get; set; } = default!;
    [MaxLength(1000)] public string? Description { get; set; }
    public int? Year { get; set; }
    public decimal? Price { get; set; }
    public string? ListingType { get; set; } = "fixed";
    public string? ListingStatus { get; set; } = "active";

    // Images
    public string? PrimaryImageUrl { get; set; }
    public List<string>? ImageUrls { get; set; }

    // Optional subtype
    public string? Brand { get; set; }
    public string? Model { get; set; }
}

public class ListingUpdateRequest
{
    [MaxLength(300)] public string? Title { get; set; }
    [MaxLength(1000)] public string? Description { get; set; }
    public int? Year { get; set; }
    public decimal? Price { get; set; }
    public string? ListingType { get; set; }
    public string? ListingStatus { get; set; }

    // Images (replace all if provided)
    public string? PrimaryImageUrl { get; set; }
    public List<string>? ImageUrls { get; set; }

    // Optional subtype
    public string? Brand { get; set; }
    public string? Model { get; set; }
}

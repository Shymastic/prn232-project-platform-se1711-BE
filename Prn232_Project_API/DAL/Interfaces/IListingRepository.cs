using DAL.Models;

namespace DAL.Interfaces;

public interface IListingRepository : IGenericRepository<Listing>
{
    Task<(IReadOnlyList<Listing> Items, int Total)> SearchAsync(
        string? keyword,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        string? listingType,
        string? listingStatus,
        int? yearFrom,
        int? yearTo,
        string sortBy,
        bool asc,
        int page,
        int pageSize);

    Task<Listing?> GetWithDetailsAsync(int id);

    Task ReplaceImagesAsync(int listingId, IEnumerable<(string Url, bool IsPrimary)> images);

    Task DeleteSubDetailsIfAnyAsync(int listingId); // BatteryDetail/EbikeDetail
}

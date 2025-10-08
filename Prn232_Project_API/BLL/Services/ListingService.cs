using BLL.DTO;
using BLL.Interfaces;
using DAL;
using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace BLL.Services;

public class ListingService : IListingService
{
    private readonly IListingRepository _repo;
    private readonly VehicleBatteryMarketDbContext _db;

    public ListingService(IListingRepository repo, DAL.VehicleBatteryMarketDbContext db)
    {
        _repo = repo;
        _db = db;
    }

    public async Task<PagedResult<ListingDto>> SearchAsync(ListingSearchRequest req)
    {
        var (items, total) = await _repo.SearchAsync(
            req.Keyword, req.CategoryId, req.MinPrice, req.MaxPrice,
            req.ListingType, req.ListingStatus, req.YearFrom, req.YearTo,
            req.SortBy ?? "createdAt", (req.SortDir ?? "desc").Equals("asc", StringComparison.OrdinalIgnoreCase),
            Math.Max(1, req.Page), Math.Clamp(req.PageSize, 1, 200));

        // join Categories để lấy tên (Listing không có nav Category)
        var categoryDict = await _db.Categories.AsNoTracking()
            .ToDictionaryAsync(c => c.CategoryId, c => c.Name);

        var dtos = items.Select(e => ToDto(e, categoryDict)).ToList();

        return new PagedResult<ListingDto>
        {
            Items = dtos,
            TotalItems = total,
            Page = Math.Max(1, req.Page),
            PageSize = Math.Clamp(req.PageSize, 1, 200)
        };
    }

    public async Task<ListingDto?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetWithDetailsAsync(id);
        if (entity == null) return null;

        var cates = await _db.Categories.AsNoTracking()
            .ToDictionaryAsync(c => c.CategoryId, c => c.Name);

        return ToDto(entity, cates);
    }

    public async Task<int> CreateAsync(int memberId, ListingCreateRequest req)
    {
        var listing = new Listing
        {
            MemberId = memberId,
            CategoryId = req.CategoryId,
            Title = req.Title,
            Description = req.Description,
            Year = req.Year,
            Price = req.Price,
            ListingType = string.IsNullOrWhiteSpace(req.ListingType) ? "fixed" : req.ListingType,
            ListingStatus = string.IsNullOrWhiteSpace(req.ListingStatus) ? "active" : req.ListingStatus,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(listing);
        await _repo.SaveChangesAsync();

        // images
        var allImages = new List<(string Url, bool IsPrimary)>();
        if (!string.IsNullOrWhiteSpace(req.PrimaryImageUrl))
            allImages.Add((req.PrimaryImageUrl!, true));
        if (req.ImageUrls != null)
        {
            foreach (var u in req.ImageUrls.Where(x => !string.IsNullOrWhiteSpace(x)))
                allImages.Add((u, false));
        }
        if (allImages.Count > 0)
        {
            await _repo.ReplaceImagesAsync(listing.ListingId, allImages);
        }

        // sub-details
        if (!string.IsNullOrWhiteSpace(req.Brand) || !string.IsNullOrWhiteSpace(req.Model))
        {
            if (req.CategoryId == 1) // Battery
            {
                _db.BatteryDetails.Add(new BatteryDetail
                {
                    ListingId = listing.ListingId,
                    Brand = req.Brand,
                    Model = req.Model
                });
            }
            else if (req.CategoryId == 2) // E-Bike
            {
                _db.EbikeDetails.Add(new EbikeDetail
                {
                    ListingId = listing.ListingId,
                    Brand = req.Brand,
                    Model = req.Model
                });
            }
        }

        await _repo.SaveChangesAsync();
        return listing.ListingId;
    }

    public async Task<bool> UpdateAsync(int id, int memberId, ListingUpdateRequest req)
    {
        var entity = await _repo.GetWithDetailsAsync(id);
        if (entity == null) return false;
        if (entity.MemberId != memberId) return false; // quyền sở hữu

        if (req.Title != null) entity.Title = req.Title;
        if (req.Description != null) entity.Description = req.Description;
        if (req.Year.HasValue) entity.Year = req.Year;
        if (req.Price.HasValue) entity.Price = req.Price;
        if (req.ListingType != null) entity.ListingType = req.ListingType;
        if (req.ListingStatus != null) entity.ListingStatus = req.ListingStatus;

        _repo.Update(entity);

        // images (replace nếu người dùng gửi vào danh sách)
        if (req.PrimaryImageUrl != null || req.ImageUrls != null)
        {
            var imgs = new List<(string Url, bool IsPrimary)>();
            if (!string.IsNullOrWhiteSpace(req.PrimaryImageUrl))
                imgs.Add((req.PrimaryImageUrl!, true));
            if (req.ImageUrls != null)
                imgs.AddRange(req.ImageUrls.Where(u => !string.IsNullOrWhiteSpace(u)).Select(u => (u, false)));
            await _repo.ReplaceImagesAsync(entity.ListingId, imgs);
        }

        // sub-details
        if (req.Brand != null || req.Model != null)
        {
            // Xác định theo dữ liệu chi tiết hiện có
            if (entity.BatteryDetail != null)
            {
                entity.BatteryDetail.Brand = req.Brand ?? entity.BatteryDetail.Brand;
                entity.BatteryDetail.Model = req.Model ?? entity.BatteryDetail.Model;
            }
            else if (entity.EbikeDetail != null)
            {
                entity.EbikeDetail.Brand = req.Brand ?? entity.EbikeDetail.Brand;
                entity.EbikeDetail.Model = req.Model ?? entity.EbikeDetail.Model;
            }
        }

        await _repo.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id, int memberId)
    {
        var entity = await _repo.GetWithDetailsAsync(id);
        if (entity == null) return false;
        if (entity.MemberId != memberId) return false;

        await _repo.DeleteSubDetailsIfAnyAsync(entity.ListingId); // vì không cascade
        _repo.Remove(entity);
        await _repo.SaveChangesAsync();
        return true;
    }

    private static ListingDto ToDto(Listing e, IDictionary<int, string> categories)
    {
        string? primary = e.ListingImages.FirstOrDefault(i => i.IsPrimary == true)?.Url
                        ?? e.ListingImages.FirstOrDefault()?.Url;

        var dto = new ListingDto
        {
            ListingId = e.ListingId,
            MemberId = e.MemberId,
            CategoryId = e.CategoryId,
            CategoryName = categories.TryGetValue(e.CategoryId, out var n) ? n : null,
            Title = e.Title,
            Description = e.Description,
            Year = e.Year,
            Price = e.Price,
            ListingType = e.ListingType,
            ListingStatus = e.ListingStatus,
            CreatedAt = e.CreatedAt,
            SellerDisplayName = e.Member?.DisplayName,
            SellerEmail = e.Member?.Email,
            PrimaryImageUrl = primary,
            ImageUrls = e.ListingImages.Select(i => i.Url).ToList(),
            Brand = e.BatteryDetail?.Brand ?? e.EbikeDetail?.Brand,
            Model = e.BatteryDetail?.Model ?? e.EbikeDetail?.Model
        };
        return dto;
    }
}

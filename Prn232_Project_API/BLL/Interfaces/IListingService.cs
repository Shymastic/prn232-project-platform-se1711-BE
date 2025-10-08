using BLL.DTO;

namespace BLL.Interfaces;

public interface IListingService
{
    Task<PagedResult<ListingDto>> SearchAsync(ListingSearchRequest req);
    Task<ListingDto?> GetByIdAsync(int id);

    Task<int> CreateAsync(int memberId, ListingCreateRequest req);
    Task<bool> UpdateAsync(int id, int memberId, ListingUpdateRequest req);
    Task<bool> DeleteAsync(int id, int memberId);
}

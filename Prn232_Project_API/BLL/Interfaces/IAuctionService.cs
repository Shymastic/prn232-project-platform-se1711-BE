using BLL.DTO;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IAuctionService
    {
        Task<AuctionResponse> CreateAuction(AuctionCreateRequest auction);
        Task<AuctionResponse?> GetAuctionById(int auctionId);
        Task<List<AuctionResponse>> GetAuctionsBySellerId(int sellerId);
        Task<AuctionResponse> UpdateAuction(AuctionUpdateRequest auction);
        Task DeleteAuction(int auctionId);
        Task<List<AuctionResponse>> GetAllAuctions();
        Task<List<AuctionResponse>> GetActiveAuctions();
    }
}

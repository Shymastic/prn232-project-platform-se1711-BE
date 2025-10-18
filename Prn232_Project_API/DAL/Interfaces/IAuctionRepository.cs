using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IAuctionRepository
    {
        Task CreateAuction(Auction auction);
        Task<Auction?> GetAuctionById(int auctionId);
        Task<List<Auction>> GetAuctionsBySellerId(int sellerId);
        Task UpdateAuction(Auction auction);
        Task DeleteAuction(int auctionId);
        Task<List<Auction>> GetAllAuctions();
        Task<List<Auction>> GetActiveAuctions();
    }
}

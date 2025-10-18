using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Interfaces
{
    public interface IBidRepository
    {
        Task CreateBid(Bid bid);
        Task<Bid?> GetBidById(int bidId);
        Task<List<Bid>> GetBidsByAuctionId(int auctionId);
        Task UpdateBid(Bid bid);
        Task DeleteBid(int bidId);
    }
}

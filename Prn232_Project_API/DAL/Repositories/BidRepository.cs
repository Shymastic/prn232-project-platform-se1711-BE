using DAL.Interfaces;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class BidRepository : GenericRepository<Bid>, IBidRepository
    {
        public BidRepository(VehicleBatteryMarketDbContext context) : base(context)
        {
        }
        public async Task CreateBid(Bid bid)
        {
            await AddAsync(bid);
        }
        public async Task DeleteBid(int bidId)
        {
            var bid = await GetByIdAsync(bidId);
            if (bid != null)
            {
                Remove(bid);
            }
        }
        public async Task<Bid?> GetBidById(int bidId)
        {
            return await GetByIdAsync(bidId);
        }

        public async Task<int> GetBidCountForAuction(int auctionId)
        {
            return await _context.Bids.CountAsync(b => b.AuctionId == auctionId);
        }

        public async Task<List<Bid>> GetBidsByAuctionId(int auctionId)
        {
            return await _context.Bids.Where(b => b.AuctionId == auctionId).ToListAsync();
        }

        public async Task<List<Bid>> GetBidsByBidderId(int bidderId)
        {
            return await _context.Bids.Where(b => b.BidderId == bidderId).ToListAsync();
        }

        public async Task<Bid?> GetHighestBid(int auctionId)
        {
            return await _context.Bids
                .Where(b => b.AuctionId == auctionId)
                .OrderByDescending(b => b.Amount)
                .FirstOrDefaultAsync();
        }
        /*        public async Task UpdateBid(Bid bid)
       {
           Update(bid);
       }*/

    }
}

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
    public class AuctionRepository : GenericRepository<Auction>, IAuctionRepository
    {
        public AuctionRepository(VehicleBatteryMarketDbContext context) : base(context)
        {
        }

        public async Task CreateAuction(Auction auction)
        {
            await AddAsync(auction);
        }

        public async Task DeleteAuction(int auctionId)
        {
            var auction = await _context.Auctions.FindAsync(auctionId);
            if (auction != null)
            {
                Remove(auction);
            }
        }

        public async Task<List<Auction>> GetActiveAuctions()
        {
            return await _context.Auctions
                .Where(a => a.Status == "Active" && a.AuctionEnd > DateTime.UtcNow)
                .ToListAsync();
        }

        public async Task<List<Auction>> GetAllAuctions()
        {
            return await _context.Auctions.ToListAsync();
        }

        public async Task<Auction?> GetAuctionById(int auctionId)
        {
            return await _context.Auctions
                .Include(a => a.Bids)
                .FirstOrDefaultAsync(a => a.AuctionId == auctionId);
        }

        public async Task<List<Auction>> GetAuctionsBySellerId(int sellerId)
        {
            return await _context.Auctions
                .Include(a => a.Listing)
                .Where(a => a.Listing.MemberId == sellerId)
                .ToListAsync();
        }

        public async Task UpdateAuction(Auction auction)
        {
            Update(auction);
        }
    }
}

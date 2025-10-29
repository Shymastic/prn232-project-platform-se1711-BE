using BLL.DTO;
using BLL.Interfaces;
using DAL.Interfaces;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class AuctionService : IAuctionService
    {
        private readonly IAuctionRepository _auctionRepository;

        public AuctionService(IAuctionRepository auctionRepository)
        {
            _auctionRepository = auctionRepository;
        }

        public async Task CreateAuction(AuctionCreateRequest auction)
        {
            if(auction.EndDate <= auction.StartDate)
            {
                throw new Exception("End date must be after start date.");
            }
            if(auction.StartDate <= DateTime.UtcNow)
            {
                throw new Exception("Start date must be in the future.");
            }
            if(auction.StartingPrice <= 0)
            {
                throw new Exception("Starting price must be greater than zero.");
            }
            if(auction.EndDate <= DateTime.UtcNow)
            {
                throw new Exception("End date must be in the future.");
            }
            if(await _auctionRepository.GetAuctionById(auction.ListingId) != null)
            {
                throw new Exception("An auction for this listing already exists.");
            }
            if(auction.ListingId <= 0)
            {
                throw new Exception("Invalid listing ID.");
            }
            if(auction.StartingPrice < 0)
            {
                throw new Exception("Starting price cannot be negative.");
            }
            if(auction.StartDate == default)
            {
                throw new Exception("Invalid start date.");
            }
            if(auction.EndDate == default)
            {
                throw new Exception("Invalid end date.");
            }
            var auctionEntity = new Auction
            {
                ListingId = auction.ListingId,
                StartPrice = auction.StartingPrice,
                AuctionStart = auction.StartDate,
                AuctionEnd = auction.EndDate,
            };
            await _auctionRepository.CreateAuction(auctionEntity);
        }

        public async Task DeleteAuction(int auctionId)
        {
            await _auctionRepository.DeleteAuction(auctionId);
        }

        public async Task<List<AuctionResponse>> GetActiveAuctions()
        {
            var auctions = await _auctionRepository.GetActiveAuctions();
            return auctions.Select(a => MapToResponse(a)).ToList();
        }

        public async Task<List<AuctionResponse>> GetAllAuctions()
        {
            var auctions = await _auctionRepository.GetAllAuctions();
            return auctions.Select(a => MapToResponse(a)).ToList();
        }

        public async Task<AuctionResponse?> GetAuctionById(int auctionId)
        {
            var auction = await _auctionRepository.GetAuctionById(auctionId);
            return auction == null ? null : MapToResponse(auction);
        }

        public async Task<List<AuctionResponse>> GetAuctionsBySellerId(int sellerId)
        {
            var auctions = await _auctionRepository.GetAuctionsBySellerId(sellerId);
            return auctions.Select(a => MapToResponse(a)).ToList();
        }

        public async Task UpdateAuction(AuctionUpdateRequest update)
        {
            var auction = await _auctionRepository.GetAuctionById(update.Id);
            if (auction == null)
            {
                throw new Exception($"Auction with ID {update.Id} not found.");
            }
            if (update.EndDate <= update.StartDate)
            {
                throw new Exception("End date must be after start date.");
            }
            if (update.StartDate <= DateTime.UtcNow)
            {
                throw new Exception("Start date must be in the future.");
            }
            if(update.StartingPrice <= 0)
            {
                throw new Exception("Starting price must be greater than zero.");
            }
            if (update.EndDate <= DateTime.UtcNow)
            {
                throw new Exception("End date must be in the future.");
            }
            if(auction.Bids != null && auction.Bids.Any())
            {
                throw new Exception("Cannot update auction that already has bids.");
            }
            auction.StartPrice = update.StartingPrice;
            auction.AuctionStart = update.StartDate;
            auction.AuctionEnd = update.EndDate;
            var auctionEntity = auction;
            await _auctionRepository.UpdateAuction(auctionEntity);
        }

        private static AuctionResponse MapToResponse(Auction auction)
        {
            return new AuctionResponse
            {
                Id = auction.AuctionId,
                ListingId = auction.ListingId,
                Title = auction.Listing.Title,
                Description = auction.Listing.Description ?? string.Empty,
                ListingType = auction.Listing.ListingType ?? string.Empty,
                StartingPrice = auction.StartPrice,
                StartDate = auction.AuctionStart,
                EndDate = auction.AuctionEnd,
                SellerId = auction.Listing.MemberId,
            };
        }
    }
}

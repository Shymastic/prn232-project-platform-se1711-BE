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
        private readonly IListingRepository _listingRepository;
        private readonly IMemberRepository _memberRepository;

        public AuctionService(
            IAuctionRepository auctionRepository,
            IListingRepository listingRepository,
            IMemberRepository memberRepository)
        {
            _auctionRepository = auctionRepository;
            _listingRepository = listingRepository;
            _memberRepository = memberRepository;
        }

        public async Task<AuctionResponse> CreateAuction(AuctionCreateRequest auction)
        {
            if (auction.EndDate <= auction.StartDate)
            {
                throw new Exception("End date must be after start date.");
            }
            if (auction.StartDate <= DateTime.UtcNow)
            {
                throw new Exception("Start date must be in the future.");
            }
            if (auction.StartingPrice <= 0)
            {
                throw new Exception("Starting price must be greater than zero.");
            }
            if (auction.EndDate <= DateTime.UtcNow)
            {
                throw new Exception("End date must be in the future.");
            }
            if (await _auctionRepository.GetAuctionById(auction.ListingId) != null)
            {
                throw new Exception("An auction for this listing already exists.");
            }
            if (auction.ListingId <= 0)
            {
                throw new Exception("Invalid listing ID.");
            }
            if (auction.StartingPrice < 0)
            {
                throw new Exception("Starting price cannot be negative.");
            }
            if (auction.StartDate == default)
            {
                throw new Exception("Invalid start date.");
            }
            if (auction.EndDate == default)
            {
                throw new Exception("Invalid end date.");
            }

            // Update listing type to Auction
            var listing = await _listingRepository.GetByIdAsync(auction.ListingId);
            if (listing != null)
            {
                listing.ListingType = "Auction";
                _listingRepository.Update(listing);
            }

            var auctionEntity = new Auction
            {
                ListingId = auction.ListingId,
                StartPrice = auction.StartingPrice,
                AuctionStart = auction.StartDate,
                AuctionEnd = auction.EndDate,
            };
            await _auctionRepository.CreateAuction(auctionEntity);
            var result = await _auctionRepository.GetAuctionById(auctionEntity.AuctionId);
            return await MapToResponseAsync(result!);
        }

        public async Task DeleteAuction(int auctionId)
        {
            // Get auction before deleting to update listing type
            var auction = await _auctionRepository.GetAuctionById(auctionId);
            if (auction != null)
            {
                if(auction.AuctionStart <= DateTime.UtcNow)
                {
                    throw new Exception("Cannot delete an auction that has already started.");
                }
                if(auction.CurrentWinner != null)
                {
                    throw new Exception("Cannot delete an auction that has bids.");
                }
                var listing = await _listingRepository.GetByIdAsync(auction.ListingId);
                if (listing != null)
                {
                    listing.ListingType = "Sale";
                    _listingRepository.Update(listing);
                }
            }

            await _auctionRepository.DeleteAuction(auctionId);
        }

        public async Task<List<AuctionResponse>> GetActiveAuctions()
        {
            var auctions = await _auctionRepository.GetActiveAuctions();
            var responses = new List<AuctionResponse>();
            foreach (var auction in auctions)
            {
                responses.Add(await MapToResponseAsync(auction));
            }
            return responses;
        }

        public async Task<List<AuctionResponse>> GetAllAuctions()
        {
            var auctions = await _auctionRepository.GetAllAuctions();
            var responses = new List<AuctionResponse>();
            foreach (var auction in auctions)
            {
                responses.Add(await MapToResponseAsync(auction));
            }
            return responses;
        }

        public async Task<AuctionResponse?> GetAuctionById(int auctionId)
        {
            var auction = await _auctionRepository.GetAuctionById(auctionId);
            if (auction == null) return null;

            return await MapToResponseAsync(auction);
        }

        public async Task<List<AuctionResponse>> GetAuctionsBySellerId(int sellerId)
        {
            var auctions = await _auctionRepository.GetAuctionsBySellerId(sellerId);
            var responses = new List<AuctionResponse>();
            foreach (var auction in auctions)
            {
                responses.Add(await MapToResponseAsync(auction));
            }
            return responses;
        }

        public async Task<AuctionResponse> UpdateAuction(AuctionUpdateRequest update)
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
            if (update.StartingPrice <= 0)
            {
                throw new Exception("Starting price must be greater than zero.");
            }
            if (update.EndDate <= DateTime.UtcNow)
            {
                throw new Exception("End date must be in the future.");
            }
            if (auction.Bids != null && auction.Bids.Any())
            {
                throw new Exception("Cannot update auction that already has bids.");
            }
            auction.StartPrice = update.StartingPrice;
            auction.AuctionStart = update.StartDate;
            auction.AuctionEnd = update.EndDate;
            var auctionEntity = auction;
            await _auctionRepository.UpdateAuction(auctionEntity);
            var result = await _auctionRepository.GetAuctionById(update.Id);
            return await MapToResponseAsync(result!);
        }

        private async Task<AuctionResponse> MapToResponseAsync(Auction auction)
        {
            // Fetch listing details (may already be included via navigation property)
            var listing = auction.Listing ?? await _listingRepository.GetByIdAsync(auction.ListingId);

            // Fetch seller details
            MemberInfoDto? seller = null;
            if (listing != null)
            {
                var sellerEntity = await _memberRepository.GetByIdAsync(listing.MemberId);
                if (sellerEntity != null)
                {
                    seller = new MemberInfoDto
                    {
                        MemberId = sellerEntity.MemberId,
                        DisplayName = sellerEntity.DisplayName,
                        Email = sellerEntity.Email,
                        Phone = sellerEntity.Phone
                    };
                }
            }

            return new AuctionResponse
            {
                Id = auction.AuctionId,
                Listing = listing != null ? new ListingInfoDto
                {
                    ListingId = listing.ListingId,
                    Title = listing.Title,
                    Description = listing.Description,
                    Price = listing.Price,
                    ListingType = "Auction"  // Always set to Auction in auction response
                } : new ListingInfoDto { ListingId = auction.ListingId, ListingType = "Auction" },
                StartingPrice = auction.StartPrice,
                StartDate = auction.AuctionStart,
                EndDate = auction.AuctionEnd,
                Seller = seller ?? new MemberInfoDto { MemberId = listing?.MemberId ?? 0 }
            };
        }
    }
}
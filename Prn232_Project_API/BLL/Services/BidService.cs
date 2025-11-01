//using BLL.DTO;
//using BLL.Interfaces;
//using DAL.Interfaces;
//using DAL.Models;
//using DAL.Enums;
//using Microsoft.AspNetCore.SignalR;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using BLL.Hubs;

//namespace BLL.Services
//{
//    public class BidService : IBidService
//    {
//        private readonly IBidRepository _bidRepository;
//        private readonly IAuctionRepository _auctionRepository;
//        private readonly IHubContext<AuctionHub> _hubContext;

//        public BidService(
//            IBidRepository bidRepository,
//            IAuctionRepository auctionRepository,
//            IHubContext<AuctionHub> hubContext)
//        {
//            _bidRepository = bidRepository;
//            _auctionRepository = auctionRepository;
//            _hubContext = hubContext;
//        }

//        public async Task<BidResponse> PlaceBid(BidCreateRequest request)
//        {
//            // Get auction with current bids
//            var auction = await _auctionRepository.GetAuctionById(request.AuctionId);
//            if (auction == null)
//            {
//                throw new Exception("Auction not found.");
//            }

//            // Validate auction status
//            if (auction.Status != AuctionStatus.Active)
//            {
//                throw new Exception("Auction is not active.");
//            }

//            // Validate auction timing
//            var now = DateTime.UtcNow;
//            if (now < auction.AuctionStart)
//            {
//                throw new Exception("Auction has not started yet.");
//            }
//            if (now > auction.AuctionEnd)
//            {
//                throw new Exception("Auction has ended.");
//            }

//            // Validate bidder is not the seller
//            if (request.BidderId == auction.Listing.MemberId)
//            {
//                throw new Exception("Seller cannot bid on their own auction.");
//            }

//            // Validate bid amount
//            if (request.Amount <= 0)
//            {
//                throw new Exception("Bid amount must be greater than zero.");
//            }

//            // Get current highest bid
//            var currentHighestBid = auction.CurrentPrice ?? auction.StartPrice;

//            // Minimum bid increment (e.g., 1% or a fixed amount)
//            var minimumBid = currentHighestBid + (currentHighestBid * 0.01m);

//            if (request.Amount <= currentHighestBid)
//            {
//                throw new Exception($"Bid must be higher than current price of {currentHighestBid:C}.");
//            }

//            if (request.Amount < minimumBid)
//            {
//                throw new Exception($"Bid must be at least {minimumBid:C}.");
//            }

//            // Check if bidder is already the highest bidder
//            if (auction.CurrentWinnerId == request.BidderId)
//            {
//                throw new Exception("You are already the highest bidder.");
//            }

//            // Create bid entity
//            var bid = new Bid
//            {
//                AuctionId = request.AuctionId,
//                BidderId = request.BidderId,
//                Amount = request.Amount,
//                CreatedAt = DateTime.UtcNow
//            };

//            // Save bid
//            await _bidRepository.CreateBid(bid);

//            // Update auction current price and winner
//            auction.CurrentPrice = request.Amount;
//            auction.CurrentWinnerId = request.BidderId;
//            await _auctionRepository.UpdateAuction(auction);

//            // Prepare response
//            var response = new BidResponse
//            {
//                BidId = bid.BidId,
//                AuctionId = bid.AuctionId,
//                BidderId = bid.BidderId,
//                Amount = bid.Amount,
//                CreatedAt = bid.CreatedAt ?? DateTime.UtcNow
//            };

//            // Send real-time update via SignalR
//            await NotifyNewBid(auction.AuctionId, response);

//            return response;
//        }

//        public async Task<List<BidResponse>> GetBidsByAuctionId(int auctionId)
//        {
//            var bids = await _bidRepository.GetBidsByAuctionId(auctionId);
//            return bids.Select(b => new BidResponse
//            {
//                BidId = b.BidId,
//                AuctionId = b.AuctionId,
//                BidderId = b.BidderId,
//                BidderName = b.Bidder?.DisplayName ?? "Unknown",
//                Amount = b.Amount,
//                CreatedAt = b.CreatedAt ?? DateTime.UtcNow
//            }).OrderByDescending(b => b.Amount).ToList();
//        }

//        public async Task<List<BidResponse>> GetBidsByBidderId(int bidderId)
//        {
//            var bids = await _bidRepository.GetBidsByBidderId(bidderId);
//            return bids.Select(b => new BidResponse
//            {
//                BidId = b.BidId,
//                AuctionId = b.AuctionId,
//                BidderId = b.BidderId,
//                Amount = b.Amount,
//                CreatedAt = b.CreatedAt ?? DateTime.UtcNow
//            }).OrderByDescending(b => b.CreatedAt).ToList();
//        }

//        public async Task<BidResponse?> GetHighestBid(int auctionId)
//        {
//            var bid = await _bidRepository.GetHighestBid(auctionId);
//            if (bid == null) return null;

//            return new BidResponse
//            {
//                BidId = bid.BidId,
//                AuctionId = bid.AuctionId,
//                BidderId = bid.BidderId,
//                BidderName = bid.Bidder?.DisplayName ?? "Unknown",
//                Amount = bid.Amount,
//                CreatedAt = bid.CreatedAt ?? DateTime.UtcNow
//            };
//        }

//        private async Task NotifyNewBid(int auctionId, BidResponse bid)
//        {
//            // Notify all clients watching this auction
//            await _hubContext.Clients.Group($"auction_{auctionId}")
//                .SendAsync("ReceiveNewBid", new
//                {
//                    auctionId,
//                    bidId = bid.BidId,
//                    bidderId = bid.BidderId,
//                    bidderName = bid.BidderName,
//                    amount = bid.Amount,
//                    timestamp = bid.CreatedAt
//                });
//        }
//    }
//}
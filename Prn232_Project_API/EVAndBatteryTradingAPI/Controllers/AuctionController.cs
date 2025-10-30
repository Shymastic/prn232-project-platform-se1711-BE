using BLL.DTO;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace APIEVAndBatteryTradingAPI.Controllers
{
    [ApiController]
    [Route("api/auctions")]
    public class AuctionsController : ControllerBase
    {
        private readonly IAuctionService _auctionService;
        private readonly IBidService _bidService;

        public AuctionsController(IAuctionService auctionService, IBidService bidService)
        {
            _auctionService = auctionService;
            _bidService = bidService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAuctions()
        {
            try
            {
                var auctions = await _auctionService.GetAllAuctions();
                return Ok(auctions);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveAuctions()
        {
            try
            {
                var auctions = await _auctionService.GetActiveAuctions();
                return Ok(auctions);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuctionById(int id)
        {
            try
            {
                var auction = await _auctionService.GetAuctionById(id);
                if (auction == null)
                {
                    return NotFound(new { error = "Auction not found" });
                }
                return Ok(auction);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuction([FromBody] AuctionCreateRequest request)
        {
            try
            {
                await _auctionService.CreateAuction(request);
                return Ok(new { message = "Auction created successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuction(int id, [FromBody] AuctionUpdateRequest request)
        {
            try
            {
                if (id != request.Id)
                {
                    return BadRequest(new { error = "ID mismatch" });
                }
                await _auctionService.UpdateAuction(request);
                return Ok(new { message = "Auction updated successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuction(int id)
        {
            try
            {
                await _auctionService.DeleteAuction(id);
                return Ok(new { message = "Auction deleted successfully" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        // Bid Endpoints
        [HttpPost("{auctionId}/bids")]
        public async Task<IActionResult> PlaceBid(int auctionId, [FromBody] BidCreateRequest request)
        {
            try
            {
                if (auctionId != request.AuctionId)
                {
                    return BadRequest(new { error = "Auction ID mismatch" });
                }
                var bid = await _bidService.PlaceBid(request);
                return Ok(bid);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{auctionId}/bids")]
        public async Task<IActionResult> GetBidsByAuction(int auctionId)
        {
            try
            {
                var bids = await _bidService.GetBidsByAuctionId(auctionId);
                return Ok(bids);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("{auctionId}/bids/highest")]
        public async Task<IActionResult> GetHighestBid(int auctionId)
        {
            try
            {
                var bid = await _bidService.GetHighestBid(auctionId);
                if (bid == null)
                {
                    return NotFound(new { error = "No bids found for this auction" });
                }
                return Ok(bid);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }

    [ApiController]
    [Route("api/bids")]
    public class BidsController : ControllerBase
    {
        private readonly IBidService _bidService;

        public BidsController(IBidService bidService)
        {
            _bidService = bidService;
        }

        [HttpGet("bidder/{bidderId}")]
        public async Task<IActionResult> GetBidsByBidder(int bidderId)
        {
            try
            {
                var bids = await _bidService.GetBidsByBidderId(bidderId);
                return Ok(bids);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }
}
using BLL.DTO;
using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace APIEVAndBatteryTradingAPI.Controllers
{
    [ApiController]
    [Route("api/auction")]
    public class AuctionController : ControllerBase
    {
        private readonly IAuctionService _auctionService;
        private readonly IBidService _bidService;

        public AuctionController(IAuctionService auctionService, IBidService bidService)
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
                return Ok(new
                {
                    success = true,
                    message = "Auctions retrieved successfully",
                    data = auctions
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveAuctions()
        {
            try
            {
                var auctions = await _auctionService.GetActiveAuctions();
                return Ok(new
                {
                    success = true,
                    message = "Active auctions retrieved successfully",
                    data = auctions
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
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
                    return NotFound(new
                    {
                        success = false,
                        message = "Auction not found"
                    });
                }
                return Ok(new
                {
                    success = true,
                    message = "Auction retrieved successfully",
                    data = auction
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAuction([FromBody] AuctionCreateRequest request)
        {
            try
            {
                await _auctionService.CreateAuction(request);
                return Ok(new
                {
                    success = true,
                    message = "Auction created successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAuction(int id, [FromBody] AuctionUpdateRequest request)
        {
            try
            {
                if (id != request.Id)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "ID mismatch"
                    });
                }
                await _auctionService.UpdateAuction(request);
                return Ok(new
                {
                    success = true,
                    message = "Auction updated successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAuction(int id)
        {
            try
            {
                await _auctionService.DeleteAuction(id);
                return Ok(new
                {
                    success = true,
                    message = "Auction deleted successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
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
                    return BadRequest(new
                    {
                        success = false,
                        message = "Auction ID mismatch"
                    });
                }
                var bid = await _bidService.PlaceBid(request);
                return Ok(new
                {
                    success = true,
                    message = "Bid placed successfully",
                    data = bid
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet("{auctionId}/bids")]
        public async Task<IActionResult> GetBidsByAuction(int auctionId)
        {
            try
            {
                var bids = await _bidService.GetBidsByAuctionId(auctionId);
                return Ok(new
                {
                    success = true,
                    message = "Bids retrieved successfully",
                    data = bids
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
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
                    return NotFound(new
                    {
                        success = false,
                        message = "No bids found for this auction"
                    });
                }
                return Ok(new
                {
                    success = true,
                    message = "Highest bid retrieved successfully",
                    data = bid
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }

    [ApiController]
    [Route("api/bid")]
    public class BidController : ControllerBase
    {
        private readonly IBidService _bidService;

        public BidController(IBidService bidService)
        {
            _bidService = bidService;
        }

        [HttpGet("bidder/{bidderId}")]
        public async Task<IActionResult> GetBidsByBidder(int bidderId)
        {
            try
            {
                var bids = await _bidService.GetBidsByBidderId(bidderId);
                return Ok(new
                {
                    success = true,
                    message = "Bids retrieved successfully",
                    data = bids
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}
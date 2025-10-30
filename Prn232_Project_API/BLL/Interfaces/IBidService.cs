using BLL.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Interfaces
{
    public interface IBidService
    {
        Task<BidResponse> PlaceBid(BidCreateRequest request);
        Task<List<BidResponse>> GetBidsByAuctionId(int auctionId);
        Task<List<BidResponse>> GetBidsByBidderId(int bidderId);
        Task<BidResponse?> GetHighestBid(int auctionId);
    }
}

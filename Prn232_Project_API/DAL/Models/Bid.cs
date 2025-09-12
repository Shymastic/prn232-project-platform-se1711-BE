using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Bid
{
    public long BidId { get; set; }

    public long AuctionId { get; set; }

    public long BidderId { get; set; }

    public decimal Amount { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Auction Auction { get; set; } = null!;

    public virtual Member Bidder { get; set; } = null!;
}

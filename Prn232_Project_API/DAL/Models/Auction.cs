using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Auction
{
    public long AuctionId { get; set; }

    public long ListingId { get; set; }

    public decimal? CurrentPrice { get; set; }

    public long? CurrentWinnerId { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Bid> Bids { get; set; } = new List<Bid>();

    public virtual Member? CurrentWinner { get; set; }

    public virtual Listing Listing { get; set; } = null!;
}

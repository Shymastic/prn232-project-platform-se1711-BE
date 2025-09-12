using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Listing
{
    public long ListingId { get; set; }

    public long MemberId { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string Category { get; set; } = null!;

    public string? Make { get; set; }

    public string? Model { get; set; }

    public int? Year { get; set; }

    public int? MileageKm { get; set; }

    public int? BatteryCapacity { get; set; }

    public string? Condition { get; set; }

    public string? ListingType { get; set; }

    public decimal? Price { get; set; }

    public decimal? BuyNowPrice { get; set; }

    public decimal? StartPrice { get; set; }

    public DateTime? AuctionStart { get; set; }

    public DateTime? AuctionEnd { get; set; }

    public string? ListingStatus { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Auction? Auction { get; set; }

    public virtual ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public virtual ICollection<ListingImage> ListingImages { get; set; } = new List<ListingImage>();

    public virtual Member Member { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual ICollection<TransactionsLog> TransactionsLogs { get; set; } = new List<TransactionsLog>();
}

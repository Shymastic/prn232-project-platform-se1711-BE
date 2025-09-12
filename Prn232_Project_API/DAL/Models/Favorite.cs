using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Favorite
{
    public long FavoriteId { get; set; }

    public long MemberId { get; set; }

    public long ListingId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Listing Listing { get; set; } = null!;

    public virtual Member Member { get; set; } = null!;
}

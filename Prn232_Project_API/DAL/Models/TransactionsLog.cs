using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class TransactionsLog
{
    public long TxnId { get; set; }

    public long? MemberId { get; set; }

    public long? ListingId { get; set; }

    public long? OrderId { get; set; }

    public string EventType { get; set; } = null!;

    public string? Data { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Listing? Listing { get; set; }

    public virtual Member? Member { get; set; }

    public virtual Order? Order { get; set; }
}

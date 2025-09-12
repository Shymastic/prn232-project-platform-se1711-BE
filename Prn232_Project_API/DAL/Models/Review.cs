using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class Review
{
    public long ReviewId { get; set; }

    public long ReviewerId { get; set; }

    public long RevieweeId { get; set; }

    public long? OrderId { get; set; }

    public byte Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Order? Order { get; set; }

    public virtual Member Reviewee { get; set; } = null!;

    public virtual Member Reviewer { get; set; } = null!;
}

using System;
using System.Collections.Generic;

namespace DAL.Models;

public partial class MemberAuth
{
    public long MemberAuthId { get; set; }

    public long MemberId { get; set; }

    public string AuthType { get; set; } = null!;

    public string? Provider { get; set; }

    public string? ProviderUserId { get; set; }

    public string? PasswordHash { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Member Member { get; set; } = null!;
}

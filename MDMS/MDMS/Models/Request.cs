using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class Request
{
    public int RequestId { get; set; }

    public long ConsumerId { get; set; }

    public string Name { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string Zone { get; set; } = null!;

    public virtual Consumer? Consumer { get; set; }

    public virtual User? User { get; set; }

    public virtual Zone? ZoneNavigation { get; set; }
}

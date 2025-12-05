using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class Wallet
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public decimal Wallet1 { get; set; }

    public virtual User? User { get; set; }
}

using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class User
{
    public string UserId { get; set; } = null!;

    public string UserName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Role { get; set; } = null!;

    public virtual Consumer? Consumer { get; set; }

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();

    public virtual Wallet? Wallet { get; set; }
}

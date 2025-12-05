using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class Zone
{
    public string Zone1 { get; set; } = null!;

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();

    public virtual ICollection<Substation> Substations { get; set; } = new List<Substation>();
}

using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class Substation
{
    public string Substation1 { get; set; } = null!;

    public string? Zone { get; set; }

    public virtual ICollection<Feeder> Feeders { get; set; } = new List<Feeder>();

    public virtual Zone? ZoneNavigation { get; set; }
}

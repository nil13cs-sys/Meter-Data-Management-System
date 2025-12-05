using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class Dtr
{
    public string Dtr1 { get; set; } = null!;

    public string? Feeder { get; set; }

    public virtual Feeder? FeederNavigation { get; set; }

    public virtual ICollection<SmartMeter> SmartMeters { get; set; } = new List<SmartMeter>();
}

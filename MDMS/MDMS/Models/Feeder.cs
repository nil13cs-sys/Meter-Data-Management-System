using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class Feeder
{
    public string Feeder1 { get; set; } = null!;

    public string? Substation { get; set; }

    public virtual ICollection<Dtr> Dtrs { get; set; } = new List<Dtr>();

    public virtual Substation? SubstationNavigation { get; set; }
}

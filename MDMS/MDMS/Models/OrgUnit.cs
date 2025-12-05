using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class OrgUnit
{
    public int OrgUnitId { get; set; }

    public string MeterSerialNo { get; set; } = null!;

    public string Dtr { get; set; } = null!;

    public string Feeder { get; set; } = null!;

    public string Substation { get; set; } = null!;

    public string Zone { get; set; } = null!;

    public virtual SmartMeter? MeterSerialNoNavigation { get; set; }
}

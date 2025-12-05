using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class ConsumerMeterData
{
    public int SerialNo { get; set; }

    public string MeterSerialNo { get; set; } = null!;

    public long ConsumerId { get; set; }

    public int Reading { get; set; }

    public DateOnly DateOfReading { get; set; }

    public virtual Consumer? Consumer { get; set; }

    public virtual SmartMeter? MeterSerialNoNavigation { get; set; } 
}

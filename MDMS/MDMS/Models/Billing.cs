using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class Billing
{
    public long BillNo { get; set; }

    public string MeterSerialNo { get; set; } = null!;

    public long ConsumerId { get; set; }

    public string BillingMonth { get; set; } = null!;

    public int TotalReading { get; set; }

    public string TypeOfMeter { get; set; } = null!;

    public decimal BaseRate { get; set; }

    public decimal TariffRate { get; set; }

    public decimal TotalBill { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly? PaidDate { get; set; }

    public virtual Consumer? Consumer { get; set; }

    public virtual SmartMeter? MeterSerialNoNavigation { get; set; }
}

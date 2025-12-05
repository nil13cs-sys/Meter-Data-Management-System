using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class SmartMeter
{
    public string MeterSerialNo { get; set; } = null!;

    public string IpAddress { get; set; } = null!;

    public string Iccid { get; set; } = null!;

    public string Imsi { get; set; } = null!;

    public string Dtr { get; set; } = null!;

    public string Manufacturer { get; set; } = null!;

    public string? Firmware { get; set; }

    public string Category { get; set; } = null!;

    public int? TariffId { get; set; }

    public DateOnly InstallDate { get; set; }

    public string Status { get; set; } = null!;

    public long? ConsumerId { get; set; }

    public virtual ICollection<Billing> Billings { get; set; } = new List<Billing>();

    public virtual Consumer? Consumer { get; set; }

    public virtual ICollection<ConsumerMeterDatum> ConsumerMeterData { get; set; } = new List<ConsumerMeterDatum>();

    public virtual Dtr? DtrNavigation { get; set; }

    public virtual OrgUnit? OrgUnit { get; set; }

    public virtual Tariff? Tariff { get; set; }
}

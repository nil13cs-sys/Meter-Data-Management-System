using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class Tariff
{
    public int TariffId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<SmartMeter> SmartMeters { get; set; } = new List<SmartMeter>();

    public virtual ICollection<TariffList> TariffLists { get; set; } = new List<TariffList>();

    public virtual ICollection<TariffSlab> TariffSlabs { get; set; } = new List<TariffSlab>();
}

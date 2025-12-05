using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class TariffList
{
    public int TariffListId { get; set; }

    public int? TariffType { get; set; }

    public string Name { get; set; } = null!;

    public DateOnly EffectiveFrom { get; set; }

    public DateOnly EffectiveTo { get; set; }

    public decimal BaseRate { get; set; }

    public decimal TaxRate { get; set; }

    public virtual Tariff? TariffTypeNavigation { get; set; }
}

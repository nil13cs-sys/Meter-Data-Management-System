using System;
using System.Collections.Generic;

namespace MDMS.Models;

public partial class Consumer
{
    public long ConsumerId { get; set; }

    public string Name { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public string Address { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly CreatedAt { get; set; }

    public string CreatedBy { get; set; } = null!;

    public DateOnly UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public virtual ICollection<Billing> Billings { get; set; } = new List<Billing>();

    public virtual ICollection<ConsumerMeterDatum> ConsumerMeterData { get; set; } = new List<ConsumerMeterDatum>();

    public virtual ICollection<Request> Requests { get; set; } = new List<Request>();

    public virtual ICollection<SmartMeter> SmartMeters { get; set; } = new List<SmartMeter>();

    public virtual User? User { get; set; }
}

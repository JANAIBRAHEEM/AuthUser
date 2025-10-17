using System;
using System.Collections.Generic;

namespace AuthUser.Models;

public partial class ServiceOrder
{
    public int OrderId { get; set; }

    public int ServiceId { get; set; }

    public DateTime OrderDate { get; set; }

    public string ClientPhone { get; set; } = null!;

    public string ClientName { get; set; } = null!;

    public virtual Service? Service { get; set; } = null!;
}

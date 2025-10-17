using System;
using System.Collections.Generic;

namespace AuthUser.Models;

public partial class Service
{
    public int ServiceId { get; set; }

    public int UserId { get; set; }

    public string ServiceName { get; set; } = null!;

    public double Serviceprice { get; set; }

    public string Servicedescription { get; set; } = null!;

    public virtual ICollection<ServiceOrder> ServiceOrders { get; set; } = new List<ServiceOrder>();

    public virtual User? User { get; set; } = null!;
}

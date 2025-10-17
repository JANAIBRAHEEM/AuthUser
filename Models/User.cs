using System;
using System.Collections.Generic;

namespace AuthUser.Models;

public partial class User
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Gender { get; set; } = null!;

    public double Age { get; set; }

    public virtual ICollection<Service> Services { get; set; } = new List<Service>();
}

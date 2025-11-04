using System;
using System.Collections.Generic;

namespace PolicyManagement.Models;

public partial class Company
{
    public int CompanyId { get; set; }

    public string CompanyName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? FullName { get; set; }

    public virtual ICollection<UserNew> UserNews { get; set; } = new List<UserNew>();
}

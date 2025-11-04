using System;
using System.Collections.Generic;

namespace PolicyManagement.Models;

public partial class UserNew
{
    public int UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public int? CompanyId { get; set; }

    public string Password { get; set; } = null!;

    public int? RoleId { get; set; }

    public int? ManagerId { get; set; }

    public virtual ICollection<Adjustattendance> Adjustattendances { get; set; } = new List<Adjustattendance>();

    public virtual Company? Company { get; set; }

    public virtual ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();

    public virtual ICollection<Leaf> Leaves { get; set; } = new List<Leaf>();

    public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();

    public virtual Role? Role { get; set; }
}

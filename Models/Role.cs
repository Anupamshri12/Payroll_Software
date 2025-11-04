using System;
using System.Collections.Generic;

namespace PolicyManagement.Models;

public partial class Role
{
    public int RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<UserNew> UserNews { get; set; } = new List<UserNew>();
}

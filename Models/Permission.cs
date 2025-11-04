using System;
using System.Collections.Generic;

namespace PolicyManagement.Models;

public partial class Permission
{
    public int PermissionId { get; set; }

    public int? UserId { get; set; }

    public string ActionMethod { get; set; } = null!;

    public string Resource { get; set; } = null!;

    public virtual UserNew? User { get; set; }
}

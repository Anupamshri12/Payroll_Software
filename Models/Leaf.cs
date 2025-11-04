using System;
using System.Collections.Generic;

namespace PolicyManagement.Models;

public partial class Leaf
{
    public int LeaveId { get; set; }

    public int? UserId { get; set; }

    public int ManagerId { get; set; }

    public string LeaveStatus { get; set; } = null!;

    public DateOnly FromDate { get; set; }

    public DateOnly ToDate { get; set; }

    public string Reason { get; set; } = null!;

    public virtual UserNew? User { get; set; }
}

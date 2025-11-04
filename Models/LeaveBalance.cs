using System;
using System.Collections.Generic;

namespace PolicyManagement.Models;

public partial class LeaveBalance
{
    public int LeaveBalanceId { get; set; }

    public int? UserId { get; set; }

    public int TotalLeaves { get; set; }

    public int UsedLeaves { get; set; }

    public int LastLeaves { get; set; }

    public virtual UserNew? User { get; set; }
}

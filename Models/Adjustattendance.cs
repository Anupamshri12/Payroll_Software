using System;
using System.Collections.Generic;

namespace PolicyManagement.Models;

public partial class Adjustattendance
{
    public int AdjustId { get; set; }

    public int? UserId { get; set; }

    public int? ManagerId { get; set; }

    public TimeOnly ClockInTime { get; set; }

    public TimeOnly ClockOutTime { get; set; }

    public DateOnly Date { get; set; }

    public string? AdjustStatus { get; set; }

    public virtual UserNew? User { get; set; }
}

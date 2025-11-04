using System;
using System.Collections.Generic;

namespace PolicyManagement.Models;

public partial class AttendanceLog
{
    public int AttendanceId { get; set; }

    public int? UserId { get; set; }

    public TimeOnly? ClockInTime { get; set; }

    public TimeOnly? ClockOutTime { get; set; }

    public DateOnly Date { get; set; }

    public string Status { get; set; } = null!;
}

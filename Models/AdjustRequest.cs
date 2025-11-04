namespace PolicyManagement.Models
{
    public class AdjustRequest
    {
        public required TimeOnly ClockInTime { get; set; }
        public required TimeOnly ClockOutTime { get; set; }
        public required DateOnly Date { get; set; }
    }
}

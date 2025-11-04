namespace PolicyManagement.Models
{
    public class LeaveRequest
    {
        public required DateOnly FromDate { get; set; }
        public required DateOnly ToDate { get; set; }

        public required string Reason { get; set; }
    }
}

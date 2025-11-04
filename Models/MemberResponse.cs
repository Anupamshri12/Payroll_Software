namespace PolicyManagement.Models
{
    public class MemberResponse
    {
        public required int UserId { get; set; }
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public required int RoleId { get; set; }
        public int ManagerId { get; set; }
    }
}

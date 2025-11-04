namespace PolicyManagement.Models
{
    public class UserRegister
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }

        public required string Phone { get; set; }
        public required string Password { get; set; }
        public required int RoleId { get; set; }
        public int? ManagerId { get; set; }
    }
}

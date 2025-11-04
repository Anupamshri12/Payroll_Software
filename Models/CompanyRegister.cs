namespace PolicyManagement.Models
{
    public class CompanyRegister
    {
        public required string CompanyName { get; set; }
        public required string Email { get; set; }

        public required string FullName { get; set; }

        public required string Phone { get; set; }
        public required string Password { get; set; }
    }
}

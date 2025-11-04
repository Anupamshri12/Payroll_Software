using System.Globalization;

namespace PolicyManagement.Models
{
    public class PermRequest
    {
        public required int UserId { get; set; }
        public required string ActionMethod { get; set; }

        public required string Resource { get; set; }
    }
}

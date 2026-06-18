using System.Collections.Generic;

namespace PC_STORE_MANAGEMENT_RETAIL_SYSTEM.Core.Entities
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Administrator", "Employee", "Customer"

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}

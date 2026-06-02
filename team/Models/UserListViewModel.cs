using System.Collections.Generic;

namespace team.Models
{
    public class UserManagementIndexViewModel
    {
        public List<UserListDisplayItem> Users { get; set; } = new();
    }

    public class UserListDisplayItem
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
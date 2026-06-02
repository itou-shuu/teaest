namespace team.Models
{
    public class UserListViewModel
    {
        public int Id { get; set; }
        public int ID { get; set; }

        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
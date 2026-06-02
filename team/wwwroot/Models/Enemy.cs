using System.ComponentModel.DataAnnotations;

namespace team.wwwroot.Models
{
    public class Enemy
    {
        [Key]
        public int Id { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string? AlphabetName { get; set; }
        public string? Record { get; set; }
        public string? Memo { get; set; }
    }
}
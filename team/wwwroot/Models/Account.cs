using System.ComponentModel.DataAnnotations;

namespace team.wwwroot.Models
{
    public class Account
    {
        [Key] // これが「主キー（背番号）」であることを教える印
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        // 設計書にある項目（対戦相手登録用）
        public string? AlphabetName { get; set; }
        public string? KanjiName { get; set; }
        public string? Record { get; set; }
        public string? Memo { get; set; }
    }
}
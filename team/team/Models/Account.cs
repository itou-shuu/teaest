using System.ComponentModel.DataAnnotations;

namespace team.Models
{
    public class Account
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "メールアドレスは必須入力です。")]
        [EmailAddress(ErrorMessage = "正しいメールアドレスの形式で入力してください（@が必要です）。")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "パスワードは必須入力です。")]
        [StringLength(16, MinimumLength = 8, ErrorMessage = "パスワードは{2}桁以上、{1}桁以内で入力してください。")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
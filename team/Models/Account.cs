using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using team.Data;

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

        public static Account? Authenticate(ApplicationDbContext context, string email, string password)
        {
            return context.Accounts.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        public void Register(ApplicationDbContext context)
        {
            context.Accounts.Add(this);
            context.SaveChanges();
        }

        public static List<Account> GetAllUsers(ApplicationDbContext context)
        {
            return context.Accounts.ToList();
        }
    }
}
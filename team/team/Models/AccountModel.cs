using System.Collections.Generic;
using System.Linq;
using team.Data;

namespace team.Models
{
    public class AccountModel
    {
        private readonly ApplicationDbContext _context;

        public AccountModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // 認証（ログインチェック）処理
        public Account? Authenticate(string email, string password)
        {
            return _context.Accounts.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        // 新規登録処理
        public void Register(Account account)
        {
            _context.Accounts.Add(account);
            _context.SaveChanges();
        }

        // 全ユーザー取得処理
        public List<Account> GetAllUsers()
        {
            return _context.Accounts.ToList();
        }
    }
}
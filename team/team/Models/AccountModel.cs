using System.Collections.Generic; // データをひとまとめにする機能（Listクラスなど）を使うための名前空間
using System.Linq; // データベースの検索やデータ加工（FirstOrDefaultなど）を直感的に書くための名前空間
using team.Data; // データベースコンテキスト（ApplicationDbContext）が定義されている名前空間

namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // アカウント（ユーザー）に関するデータベース操作やビジネスロジックを集約するクラス
    public class AccountModel
    {
        private readonly ApplicationDbContext _context; // データベースへの接続・操作を担当するコンテキスト変数の定義

        // コンストラクタ：このモデルクラスが作成されるときに、外部（コントローラーなど）からDBコンテキストを受け取って格納する
        public AccountModel(ApplicationDbContext context)
        {
            _context = context; // 受け取ったDB接続情報をクラス内の変数にセットする
        }

        // 認証（ログインチェック）処理
        // 引数として画面から入力された「メールアドレス」と「パスワード」を受け取る
        // 戻り値の「Account?」の「?」は、見つからなかった場合にnullを返す可能性があることを示している
        public Account? Authenticate(string email, string password)
        {
            // Accountsテーブルの中から、メールアドレスとパスワードが両方とも一致する最初の1件（レコード）を検索して返す
            // もしも一致するユーザーがいなければ、自動的に null が返される
            return _context.Accounts.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        // 新規登録処理
        // 引数として、画面から送られてきた新しいユーザー情報（Accountオブジェクト）を受け取る
        public void Register(Account account)
        {
            _context.Accounts.Add(account); // データベースの Accounts テーブルに、新しいユーザーデータを「追加対象」としてセットする
            _context.SaveChanges(); // 追加したデータをデータベースに反映し、実際に保存（確定）する
        }

        // 全ユーザー取得処理
        // 戻り値として、登録されているすべてのアカウント情報をリスト形式（List<Account>）で返す
        public List<Account> GetAllUsers()
        {
            return _context.Accounts.ToList(); // Accountsテーブルに保存されているすべてのデータを一括で取得し、リストに変換して返す
        }
        public bool DeleteAccount(int userId)
        {
            // 1. データベースから削除対象のユーザーをIDで検索する
            var user = _context.Accounts.FirstOrDefault(u => u.Id == userId);

            // 2. もしユーザーが見つからなければ、削除失敗（false）として処理を抜ける
            if (user == null)
            {
                return false;
            }

            // 3. 見つかったユーザーデータを削除対象としてセットする
            _context.Accounts.Remove(user);

            // 4. データベースに変更を反映（保存）する
            _context.SaveChanges();

            // 5. 無事に削除できたら成功（true）を返す
            return true;
        }
    }
}
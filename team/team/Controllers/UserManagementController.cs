using Microsoft.AspNetCore.Mvc; // ASP.NET Core MVCの基本機能（ControllerやIActionResultなど）を使うための名前空間
using team.Data; // データベースコンテキスト（ApplicationDbContext）が定義されている名前空間
using team.Models; // ビューモデル（UserListViewModelなど）が定義されている名前空間
using Microsoft.AspNetCore.Authorization; // 認証・認可機能（[Authorize]属性など）を使うための名前空間
using System.Security.Claims; // ログイン中のユーザーID（Claim）を取得するために追加

namespace team.Controllers // このクラスが所属する名前空間（コントローラー層）の定義
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")] // "MyCookieAuth"というクッキー認証を必須にする
    public class UserManagementController : Controller // Controllerクラスを継承した、ユーザー管理を行うためのコントローラー
    {
        private readonly ApplicationDbContext _context; // データベース接続を保持するためのプライベート変数

        // コンストラクタ：コントローラー生成時にDBコンテキストを受け取る
        public UserManagementController(ApplicationDbContext context)
        {
            _context = context; // 受け取ったDBコンテキストをクラス内の変数に保存
        }

        // ログイン中のユーザーIDを取得するための共通プロパティ
        private int LoginUserId
        {
            get
            {
                // 認証情報からユーザーの識別子（名前識別子）の情報を探す
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                // 取得した文字列を数値（int）に変換し、成功したらその数値を、失敗したら0を返す
                return int.TryParse(userIdClaim, out var id) ? id : 0;
            }
        }

        // ユーザー一覧画面を表示するためのアクションメソッド
        public IActionResult Index()
        {
            // ユーザー操作用のビジネスロジックモデルの設計図を基に生成
            var accountModel = new team.Models.AccountModel(_context);
            var users = accountModel.GetAllUsers(); // 全ユーザー情報を取得

            // データベースの Accounts テーブルから直接、すべてのユーザーレコードをリストとして取得する
            var rawUsers = _context.Accounts.ToList();

            // 取得した生のユーザーデータを、画面表示用のデータ（UserListViewModel）のリストに詰め替える
            var viewModel = rawUsers.Select(u => new UserListViewModel
            {
                Id = u.Id, // モデルのIdプロパティに、ユーザーの識別子（Id）を設定
                ID = u.Id, // 表記揺れ対策
                UserId = u.Id, // さらに別のID用プロパティに設定
                UserName = u.Email // 画面表示上の「ユーザー名」としてメールアドレスを設定
            }).ToList(); // 詰め替えたデータをリスト形式に変換

            return View(viewModel); // ユーザー一覧の詰まったビューモデルを渡して、Indexビューを表示する
        }

        // 💡【重要修正】安全のため [HttpPost] に変更し、セキュリティトークン検証を追加
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            // 💡 他人のIDを消そうとした場合
            if (id != LoginUserId)
            {
                // 画面に表示するための警告メッセージをセットして、安全に一覧画面に押し戻す！
                TempData["ErrorMessage"] = "他人のアカウントを削除する権限はありません！";
                return RedirectToAction("Index");
            }

            // 💡 自分のIDと一致した場合のみ、以下の削除処理が安全に実行される
            var user = _context.Accounts.FirstOrDefault(u => u.Id == id);

            if (user != null) // 指定されたIDのユーザーがデータベースに存在した場合
            {
                _context.Accounts.Remove(user); // 該当するユーザーデータを削除対象としてマークする
                _context.SaveChanges(); // データベースへの削除処理を確定・保存する

                TempData["SuccessMessage"] = "アカウントを削除しました。";

                // 💡【ここが一番のポイント！】
                // 自分自身のデータを消したあとは、ログイン状態をクリアするために
                // AccountController の Logout アクションへ横流し（リダイレクト）する！
                return RedirectToAction("Logout", "Account");
            }

            return RedirectToAction("Index");
        }
    }
}
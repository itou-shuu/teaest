using Microsoft.AspNetCore.Mvc; // ASP.NET Core MVCの基本機能（ControllerやIActionResultなど）を使うための名前空間
using team.Data; // データベースコンテキスト（ApplicationDbContext）が定義されている名前空間
using team.Models; // ビューモデル（UserListViewModelなど）が定義されている名前空間
using Microsoft.AspNetCore.Authorization; // 認証・認可機能（[Authorize]属性など）を使うための名前空間

namespace team.Controllers // このクラスが所属する名前空間（コントローラー層）の定義
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")] // "MyCookieAuth"というクッキー認証を必須にする（管理者用画面などに設定されることが多い）
    public class UserManagementController : Controller // Controllerクラスを継承した、ユーザー管理を行うためのコントローラー
    {
        private readonly ApplicationDbContext _context; // データベース接続を保持するためのプライベート変数

        // コンストラクタ：コントローラー生成時にDI（依存性注入）によってDBコンテキストを受け取る
        public UserManagementController(ApplicationDbContext context)
        {
            _context = context; // 受け取ったDBコンテキストをクラス内の変数に保存
        }

        // ユーザー一覧画面を表示するためのアクションメソッド（デフォルトでGETリクエストに対応）
        public IActionResult Index()
        {
            // ユーザー操作用のビジネスロジックモデルのインスタンスを生成（※この変数 users は下で使われていません）
            var accountModel = new team.Models.AccountModel(_context);
            var users = accountModel.GetAllUsers(); // 全ユーザー情報を取得（内部ロジック用と推測されます）

            // データベースの Accounts テーブルから直接、すべてのユーザーレコードをリストとして取得する
            var rawUsers = _context.Accounts.ToList();

            // 取得した生のユーザーデータを、画面表示用のデータ（UserListViewModel）のリストに詰め替える（マッピング）
            var viewModel = rawUsers.Select(u => new UserListViewModel
            {
                Id = u.Id, // モデルのIdプロパティに、ユーザーの識別子（Id）を設定
                ID = u.Id, // 表記揺れ対策、または異なるコンポーネント用のIDプロパティに設定
                UserId = u.Id, // さらに別のID用プロパティに設定（3つとも同じユーザーIDを入れています）
                UserName = u.Email // 画面表示上の「ユーザー名」として、登録されているメールアドレス（Email）を設定
            }).ToList(); // 詰め替えたデータをリスト形式に変換

            return View(viewModel); // ユーザー一覧の詰まったビューモデルを渡して、Indexビュー（管理画面のHTML）を表示する
        }

        // 指定されたIDのユーザーを削除するためのGETアクション（対象ユーザーの id をURLから受け取る）
        // ※セキュリティの観点から、実際の運用ではデータの削除は [HttpPost] での実装が推奨されます
        [HttpGet]
        public IActionResult Delete(int id)
        {
            // データベースの Accounts テーブルから、受け取った id と一致する最初のユーザーを検索する
            var user = _context.Accounts.FirstOrDefault(u => u.Id == id);

            if (user != null) // 指定されたIDのユーザーがデータベースに存在した場合
            {
                _context.Accounts.Remove(user); // 該当するユーザーデータを削除対象としてマークする
                _context.SaveChanges(); // データベースへの削除処理を確定・保存する
            }

            return RedirectToAction("Index"); // 削除処理（または確認）が完了したら、再度ユーザー一覧画面（Index）へ戻る（リダイレクト）
        }
    }
}
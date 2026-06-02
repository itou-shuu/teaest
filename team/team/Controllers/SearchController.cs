using System.Security.Claims; // ユーザーの識別情報（クレーム）を扱うための名前空間
using Microsoft.AspNetCore.Authorization; // 認証・認可機能（[Authorize]属性など）を使うための名前空間
using Microsoft.AspNetCore.Mvc; // ASP.NET Core MVCの基本機能（ControllerやIActionResultなど）を使うための名前空間
using team.Data; // データベースコンテキスト（ApplicationDbContext）が定義されている名前空間
using team.Models; // ビューモデル（SearchItemViewModelなど）が定義されている名前空間

namespace team.Controllers // このクラスが所属する名前空間（コントローラー層）の定義
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")] // "MyCookieAuth"というクッキー認証を必須にする（未ログインならアクセス拒否）
    public class SearchController : Controller // Controllerクラスを継承した、検索機能を管理するコントローラー
    {
        private readonly EnemyModel _enemyModel; // データベース操作などのビジネスロジックをまとめたモデルクラスのプライベート変数

        // コンストラクタ：コントローラー生成時にDI（依存性注入）によってDBコンテキストを受け取る
        public SearchController(ApplicationDbContext context)
        {
            _enemyModel = new EnemyModel(context); // 受け取ったDBコンテキストを使ってEnemyModelのインスタンスを生成
        }

        // ログイン中のユーザーIDを整数（int）で取得する読み取り専用プロパティ
        // クレームから取得した文字列を int.Parse で数値に変換（「!」はnullではないことを明示する記述）
        private int LoginUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // 検索画面の表示と、検索処理を兼ねたGETアクション（検索ワードを引数 searchString で受け取る。初期値は空文字）
        [HttpGet]
        public IActionResult Index(string searchString = "")
        {
            // ログイン中のユーザーIDと、入力された検索キーワードを元に、合致する敵データを取得する
            var rawResults = _enemyModel.GetMyEnemies(LoginUserId, searchString);

            // データベースから取得した生の検索結果（エンティティ）を、画面表示用のデータ（SearchItemViewModel）のリストに詰め替える
            var viewModel = rawResults.Select(e => new SearchItemViewModel
            {
                Id = e.Id, // IDをコピー
                Name = e.Name, // 名前をコピー
                TeamName = e.TeamName, // チーム名をコピー
                AlphabetName = e.AlphabetName, // アルファベット名をコピー
                Record = e.Record, // 戦績をコピー
                Memo = e.Memo // メモをコピー
            }).ToList(); // 詰め替えたデータをリスト形式に変換

            return View(viewModel); // 検索結果が詰まったビューモデルを渡して、Indexビュー（検索画面のHTML）を表示する
        }
    }
}
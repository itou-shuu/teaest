using Microsoft.AspNetCore.Mvc; // ASP.NET Core MVCの基本機能（ControllerやIActionResultなど）を使うための名前空間
using team.Data; // データベースコンテキスト（ApplicationDbContext）が定義されている名前空間
using team.Models; // ビューモデル（EnemyDetailViewModelなど）が定義されている名前空間
using Microsoft.AspNetCore.Authorization; // 認証・認可機能（[Authorize]属性など）を使うための名前空間

namespace team.Controllers // このクラスが所属する名前空間の定義
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")] // "MyCookieAuth"というクッキー認証を必須にする（未ログインならアクセス拒否）
    public class EnemyDetailController : Controller // Controllerクラスを継承した、敵の詳細情報を管理するコントローラー
    {
        private readonly EnemyDetailModel _enemyDetailModel; // 詳細情報のビジネスロジックをまとめたモデルクラスのプライベート変数
        private readonly ApplicationDbContext _context; // データベース接続を保持するプライベート変数

        // コンストラクタ：コントローラーが生成されるときに、DI（依存性注入）によってDBコンテキストを受け取る
        public EnemyDetailController(ApplicationDbContext context)
        {
            _context = context; // 受け取ったDBコンテキストをクラス内の変数に保存
            _enemyDetailModel = new EnemyDetailModel(context); // DBコンテキストを渡して、EnemyDetailModelのインスタンスを生成
        }

        // 詳細情報の管理・編集画面（Manage）を表示するためのGETリクエスト時の処理（対象となる敵のenemyIdをURLから受け取る）
        [HttpGet]
        public IActionResult Manage(int enemyId)
        {
            // 指定された敵IDの詳細情報を取得する（存在しなければ新しく空の詳細レコードを作成または準備する処理）
            var detail = _enemyDetailModel.GetOrCreateDetail(enemyId);
            // 指定された敵IDの基本情報（チーム名など）を検索して取得する
            var enemy = _enemyDetailModel.FindEnemy(enemyId);

            if (enemy == null) // もしも対象の敵データ自体がデータベースに存在しない場合
            {
                return NotFound(); // 404 Not Found（ページが見つかりません）のエラー画面を返す
            }

            // データベースから取得した詳細データと基本データを、画面表示用のビューモデル（EnemyDetailViewModel）に詰め替える
            var viewModel = new EnemyDetailViewModel
            {
                Id = detail.Id, // 詳細データの個別IDを設定
                EnemyId = detail.EnemyId, // 紐づく敵のIDを設定
                TeamName = enemy.TeamName, // 敵の基本情報から「チーム名」をコピーして設定
                Achievement = detail.Achievement, // 実績（過去の戦績など）を設定
                MatchResult = detail.MatchResult, // 試合結果を設定
                VideoContent = detail.VideoContent, // 試合動画の内容やリンクなどを設定
                WeakPoint = detail.WeakPoint, // 分析された弱点を設定
                OtherInfo = detail.OtherInfo // その他の備考情報を設定
            };

            return View(viewModel); // 詰め替えたビューモデルを渡して、Manageビュー（編集画面のHTML）を表示する
        }

        // 編集画面から送信された詳細データを保存するPOSTリクエスト時の処理
        [HttpPost]
        [ValidateAntiForgeryToken] // CSRF（クロスサイトリクエストフォージェリ）という脆弱性対策のためのセキュリティトークン検証
        public IActionResult Save(EnemyDetailViewModel model)
        {
            // 入力値のエラーチェック。入力内容がモデルの検証ルールを満たしている場合
            if (ModelState.IsValid)
            {
                // 画面から送られてきたデータ（ビューモデル）を、データベース保存用のエンティティ（EnemyDetail）に変換する
                var detailEntity = new EnemyDetail
                {
                    Id = model.Id, // 詳細データのIDを設定
                    EnemyId = model.EnemyId, // 紐づく敵のIDを設定
                    Achievement = model.Achievement, // 実績を設定
                    MatchResult = model.MatchResult, // 試合結果を設定
                    VideoContent = model.VideoContent, // 動画内容を設定
                    WeakPoint = model.WeakPoint, // 弱点を設定
                    OtherInfo = model.OtherInfo // その他の情報を設定
                };

                _enemyDetailModel.SaveDetail(detailEntity); // データをデータベースに保存（新規追加または更新）する

                // 保存が成功したら、別のコントローラー（SearchController）の「Index」アクション（検索一覧画面など）へ画面を切り替える
                return RedirectToAction("Index", "Search");
            }

            // 入力値にエラーがあった場合は、現在の敵IDをパラメーターに付けて、再度編集画面（Manage）へリダイレクトしてやり直させる
            return RedirectToAction("Manage", new { enemyId = model.EnemyId });
        }
    }
}
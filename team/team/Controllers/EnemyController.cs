using System.Security.Claims; // ユーザーの識別情報を扱うためのコード
using Microsoft.AspNetCore.Authorization; // 認証・認可機能を使うためのコード
using Microsoft.AspNetCore.Mvc; // ASP.NET Core MVCの基本機能を使うためのコード
using team.Data; // データベースコンテキストが定義されているコード
using team.Models; // ビューモデルが定義されているコード
using team.Entities; // データベースのエンティティが定義されているコード

namespace team.Controllers // このクラスが所属する名前の宣言
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")] // "MyCookieAuth"という独自のクッキー認証を必須にする
    public class EnemyController : Controller // Controllerクラスを継承した、データを管理する
    {
        private readonly EnemyModel _enemyModel; // データベース操作などのビジネスロジックをまとめたモデルクラス of プライベート変数

        public EnemyController(ApplicationDbContext context)// コントローラーが生成されるときに呼び出され、DBコンテキストを受け取る
        {
            _enemyModel = new EnemyModel(context); // 受け取ったDB接続情報をクラス内の変数にセットする
        }

        private int LoginUserId // ログイン中のユーザーIDを取得するための詳細情報
        {
            get
            {
                // 認証情報からユーザーの識別子の情報を探す
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                // 情報から取得した文字列を数値（int）に変換できるか試み、成功したらその数値を、失敗したら0を返す
                return int.TryParse(userIdClaim, out var id) ? id : 0;
            }
        }

        // =================================================================
        // 一覧画面（Index）を表示するためのGETリクエスト時の処理
        // =================================================================
        [HttpGet]
        public IActionResult Index()
        {
            // ログイン中のユーザーIDに紐づく対戦相手一覧をモデルから取得する
            var enemies = _enemyModel.GetMyEnemies(LoginUserId, "");

            // 取得したエンティティの一覧を、画面表示用のデータ（EnemyDisplayItem）のリストに詰め替える
            var viewModel = enemies.Select(e => new EnemyDisplayItem
            {
                Id = e.Id, // IDをコピー
                TeamName = e.TeamName, // チーム名をコピー
                Record = e.Record // 戦績・記録をコピー（データベースに文字列で保存されている「〇勝〇敗」を表示）
            }).ToList(); // 詰め替えたデータをリスト形式に変換

            return View(viewModel); // 詰め替えたビューモデルを渡して、Indexビューを表示する
        }

        // =================================================================
        // 新規登録画面を表示するためのGETリクエスト時の処理
        // =================================================================
        [HttpGet]
        public IActionResult Create() // 💡重複を避けるため引数は完全に空っぽ
        {
            // 画面を開いたときは、中身が空っぽの新しい器を渡してあげるだけ
            return View(new EnemyCreateViewModel());
        }

        // =================================================================
        // 新規登録フォームから送信されたデータを受け取って保存するPOSTリクエスト時の処理
        // =================================================================
        [HttpPost]
        [ValidateAntiForgeryToken] //脆弱性対策のためのセキュリティトークン検証
        public IActionResult Create(EnemyCreateViewModel viewModel)
        {
            // 入力値のエラーチェック。ルールに違反していれば処理を中断する
            if (!ModelState.IsValid)
            {
                return View(viewModel); // 入力されたデータをそのまま保持して、エラーメッセージ付きで登録画面を再表示する
            }

            // 画面から送られてきたデータ（ビューモデル）を、データベース保存用のエンティティ（Enemy）に変換する
            var enemyEntity = new Enemy
            {
                UserId = LoginUserId, // 誰が登録したかを記録するため、ログイン中のユーザーIDを設定
                Name = string.Empty, // 不要になった名前欄は、不整合を防ぐため空文字で固定
                TeamName = viewModel.TeamName, // チーム名を設定
                AlphabetName = viewModel.AlphabetName, // アルファベット名を設定

                // 画面から送られてきた数値を「〇勝〇敗」に変換して格納
                Record = $"{viewModel.Wins}勝{viewModel.Losses}敗",

                // 💡【Null警告対策】もし画面のメモが空っぽなら安全に空文字（""）を代入
                Memo = viewModel.Memo ?? string.Empty
            };

            _enemyModel.Upsert(enemyEntity); // データをデータベースに新規追加（または更新）する

            // 💡【画面遷移バグ修正】新規登録後、本来戻るべきメインの「検索画面」へ戻す
            return RedirectToAction("Index", "Search");
        }

        // =================================================================
        // 編集画面（Edit）を表示するためのGETリクエスト時の処理
        // =================================================================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            // 指定されたIDの対戦相手のデータを取得する（他人のデータを盗み見られないようセキュリティチェック付き）
            var enemy = _enemyModel.GetByIdWithSecurity(id, LoginUserId);

            // 💡【URL直打ちバグの修正】他人のIDを直打ちされた場合は速攻で弾く！
            if (enemy == null)
            {
                return Forbid(); // アクセス拒否
            }

            // データベースの「〇勝〇敗」という文字から数字（勝数・敗数）を抜き出す解析
            int wins = 0;
            int losses = 0;
            // 💡【Null警告対策】Recordがnullの場合も考慮した安全な結合
            var recordStr = enemy.Record ?? string.Empty;
            if (!string.IsNullOrEmpty(recordStr) && recordStr.Contains("勝") && recordStr.Contains("敗"))
            {
                var parts = recordStr.Split('勝');
                int.TryParse(parts[0], out wins);
                int.TryParse(parts[1].Replace("敗", ""), out losses);
            }

            // データベースから取得したエンティティを、編集画面用のデータ（EnemyEditViewModel）に詰め替える
            var viewModel = new EnemyEditViewModel
            {
                Id = enemy.Id, // IDを設定
                TeamName = enemy.TeamName, // チーム名を設定
                AlphabetName = enemy.AlphabetName, // アルファベット名を設定
                Wins = wins, // 勝数を設定
                Losses = losses, // 敗数を設定
                Memo = enemy.Memo
            };

            return View(viewModel); // 詰め替えたビューモデルを渡して、Editビューを表示する
        }

        // =================================================================
        // 編集フォームから送信されたデータを受け取って更新するPOSTリクエスト時の処理
        // =================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(EnemyEditViewModel viewModel)
        {
            // 入力値のエラーチェック
            if (!ModelState.IsValid)
            {
                return View(viewModel); // エラーメッセージ付きで編集画面を再表示
            }

            // 画面から送られてきた変更後のデータを、データベース保存用のエンティティに変換する
            var enemyEntity = new Enemy
            {
                Id = viewModel.Id, // 更新対象のデータを特定するため、データのIDを設定
                UserId = LoginUserId, // セキュリティのため、現在のログインユーザーIDを設定
                Name = string.Empty, // 新規登録と合わせて名前欄は空文字で統一
                TeamName = viewModel.TeamName, // チーム名を設定
                AlphabetName = viewModel.AlphabetName, // アルファベット名を設定
                Record = $"{viewModel.Wins}勝{viewModel.Losses}敗", // 数値を文字列に戻してDBへ

                // 💡【Null警告対策】
                Memo = viewModel.Memo ?? string.Empty
            };

            _enemyModel.Upsert(enemyEntity); // データをデータベースに更新（上書き保存）する

            // 💡【画面遷移バグ修正】更新が完了したら、メインの「検索画面」へ戻す
            return RedirectToAction("Index", "Search");
        }

        // =================================================================
        // 削除ボタンが押されたときに実行されるPOSTリクエスト時の処理
        // =================================================================
        [HttpPost]
        [ValidateAntiForgeryToken] // セキュリティトークン検証
        public IActionResult Delete(int id)
        {
            // 指定されたIDのデータを削除する（所有者チェック付き）
            _enemyModel.DeleteIfOwner(id, LoginUserId);

            return RedirectToAction("Index", "Search"); // 削除完了後も検索画面へ
        }
    }
}
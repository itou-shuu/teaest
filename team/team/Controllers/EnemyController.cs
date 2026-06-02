using System.Security.Claims; // ユーザーの識別情報を扱うためのコード
using Microsoft.AspNetCore.Authorization; // 認証・認可機能を使うためのコード
using Microsoft.AspNetCore.Mvc; // ASP.NET Core MVCの基本機能を使うためのコード
using team.Data; // データベースコンテキストが定義されているコード
using team.Models; // ビューモデルが定義されているコード
using team.Entities; // データベースのエンティティが定義されているコード

namespace team.Controllers // このクラスが所属する名前の宣言
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")] // "MyCookieAuth"という独自のクッキー認証を必須にする
    public class EnemyController : Controller // Controllerクラスを継承した、敵データを管理する
    {
        private readonly EnemyModel _enemyModel; // データベース操作などのビジネスロジックをまとめたモデルクラスのプライベート変数

        // コントローラーが生成されるときに呼び出され、DBコンテキストを受け取る
        public EnemyController(ApplicationDbContext context)
        {
            _enemyModel = new EnemyModel(context); // 受け取ったDBコンテキストを使ってEnemyModelのインスタンスを生成
        }

        // ログイン中のユーザーIDを取得するためのプライベートなプロパティ
        private int LoginUserId
        {
            get
            {
                // 認証情報からユーザーの識別子のクレーム（情報）を探す
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                // クレームから取得した文字列を数値（int）に変換できるか試み、成功したらその数値を、失敗したら0を返す
                return int.TryParse(userIdClaim, out var id) ? id : 0;
            }
        }


        // 一覧画面（Index）を表示するためのGETリクエスト時の処理
        [HttpGet]
        public IActionResult Index()
        {
            // ログイン中のユーザーIDに紐づく敵の一覧をモデルから取得する）
            var enemies = _enemyModel.GetMyEnemies(LoginUserId, "");

            // 取得したエンティティの一覧を、画面表示用のデータ（EnemyDisplayItem）のリストに詰め替える（マッピング）
            var viewModel = enemies.Select(e => new EnemyDisplayItem
            {
                Id = e.Id, // IDをコピー
                TeamName = e.TeamName, // チーム名をコピー
                Record = e.Record // 戦績・記録をコピー
            }).ToList(); // 詰め替えたデータをリスト形式に変換

            return View(viewModel); // 詰め替えたビューモデルを渡して、Indexビューを表示する
        }

        // 新規登録画面を表示するためのGETリクエスト時の処理
        [HttpGet]
        public IActionResult Create()
        {
            return View(new EnemyCreateInputModel()); // 空の入力用ビューモデルを渡して、Createビュー（入力フォーム）を表示する
        }

        // 新規登録フォームから送信されたデータを受け取って保存するPOSTリクエスト時の処理
        [HttpPost]
        [ValidateAntiForgeryToken] // CSRF（クロスサイトリクエストフォージェリ）という脆弱性対策のためのセキュリティトークン検証
        public IActionResult Create(EnemyCreateInputModel viewModel)
        {
            // 入力値のエラーチェック（必須項目が空でないかなど）。ルールに違反していれば処理を中断する
            if (!ModelState.IsValid)
            {
                return View(viewModel); // 入力されたデータをそのまま保持して、エラーメッセージ付きで登録画面を再表示する
            }

            // 画面から送られてきたデータ（ビューモデル）を、データベース保存用のエンティティ（Enemy）に変換する
            var enemyEntity = new Enemy
            {
                UserId = LoginUserId, // 誰が登録したかを記録するため、ログイン中のユーザーIDを設定
                Name = viewModel.Name ?? string.Empty, // 名前がnullなら空文字を設定、あればその名前を設定
                TeamName = viewModel.TeamName, // チーム名を設定
                AlphabetName = viewModel.AlphabetName, // アルファベット名を設定
                Record = viewModel.Record, // 戦績を設定
                Memo = viewModel.Memo // メモを設定
            };

            _enemyModel.Upsert(enemyEntity); // データをデータベースに新規追加（または更新）する

            return RedirectToAction("Index"); // 登録が完了したら、一覧画面（Indexアクション）へ画面を切り替える（リダイレクト）
        }

        // 編集画面（Edit）を表示するためのGETリクエスト時の処理（対象データのIDをURLから受け取る）
        [HttpGet]
        public IActionResult Edit(int id)
        {
            // 指定されたIDの敵データを取得する（他人のデータを盗み見られないよう、ログイン中ユーザーIDによるセキュリティチェック付き）
            var enemy = _enemyModel.GetByIdWithSecurity(id, LoginUserId);
            if (enemy == null) // データが見つからない、または他人のデータである場合
            {
                return Forbid(); // アクセス拒否（403 Forbidden）のエラー画面を返す
            }

            // データベースから取得したエンティティを、編集画面用のデータ（EnemyEditViewModel）に詰め替える
            var viewModel = new EnemyEditViewModel
            {
                Id = enemy.Id, // IDを設定
                Name = enemy.Name, // 名前を設定
                TeamName = enemy.TeamName, // チーム名を設定
                AlphabetName = enemy.AlphabetName, // アルファベット名を設定
                Record = enemy.Record, // 戦績を設定
                Memo = enemy.Memo // メモを設定
            };

            return View(viewModel); // 詰め替えたビューモデルを渡して、Editビュー（編集フォーム）を表示する
        }

        [HttpPost]
        [ValidateAntiForgeryToken] 
        public IActionResult Edit(EnemyEditViewModel viewModel)
        {
            // 入力値のエラーチェック。ルールに違反していれば処理を中断する
            if (!ModelState.IsValid)
            {
                return View(viewModel); // 入力されたデータを保持したまま、エラーメッセージ付きで編集画面を再表示する
            }

            // 画面から送られてきた変更後のデータを、データベース保存用のエンティティに変換する
            var enemyEntity = new Enemy
            {
                Id = viewModel.Id, // 更新対象のデータを特定するため、データのIDを設定
                UserId = LoginUserId, // セキュリティのため、現在のログインユーザーIDを設定
                Name = viewModel.Name ?? string.Empty, // 名前を設定
                TeamName = viewModel.TeamName, // チーム名を設定
                AlphabetName = viewModel.AlphabetName, // アルファベット名を設定
                Record = viewModel.Record, // 戦績を設定
                Memo = viewModel.Memo // メモを設定
            };

            _enemyModel.Upsert(enemyEntity); // データをデータベースに更新（上書き保存）する

            return RedirectToAction("Index"); // 更新が完了したら、一覧画面（Indexアクション）へ画面を切り替える
        }

        // 削除ボタンが押されたときに実行されるPOSTリクエスト時の処理（対象データのIDを受け取る）
        [HttpPost]
        [ValidateAntiForgeryToken] // CSRF対策用のセキュリティトークン検証
        public IActionResult Delete(int id)
        {
            // 指定されたIDのデータを削除する（他人のデータを勝手に消せないよう、ログイン中ユーザーIDによる所有者チェック付き）
            _enemyModel.DeleteIfOwner(id, LoginUserId);

            return RedirectToAction("Index"); // 削除が完了したら、一覧画面（Indexアクション）へ画面を切り替える
        }
    }
}
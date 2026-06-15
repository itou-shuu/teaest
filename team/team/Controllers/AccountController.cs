using Microsoft.AspNetCore.Authentication; // クッキー認証機能
using Microsoft.AspNetCore.Mvc; // Web機能の根幹を使うためのライブラリを読み込んでいます
using System.Security.Claims; // ユーザーの ID や名前などの情報を扱うためのライブラリを読み込んでいます
using team.Data; // 自分のプロジェクト内にある、データベース（ApplicationDbContext）や
using team.Models; // モデル（AccountModel）を利用するために読み込んでいます

namespace team.Controllers // このファイルのクラスが team.Controllers というグループに属していることを宣言しています
{
    public class AccountController : Controller // AccountController という名前のクラスを定義しています
    {                                           // これによりWebブラウザからのリクエストを処理できるようになります

        private readonly ApplicationDbContext _context; // クラス内部で使い回すためのプライベートな変数を宣言しています,データベース操作用
        private readonly AccountModel _accountModel; // 認証や登録処理用
        // readonly をつけることで、初期化時以外での誤った書き換えを防ぎます
        public AccountController(ApplicationDbContext context) // 最初に実行されるコード,この後のコードを書きやすくするコード
        {
            _context = context; // 受け取ったデータを _context に保存
            _accountModel = new AccountModel(context); // 設計図を基に作成 _accountModel に代入
        }

        [HttpGet]
        public IActionResult Login() => View(); // ログイン用の画面を表示してブラウザに戻る

        [HttpPost]
        [ValidateAntiForgeryToken] // セキュリティ攻撃を防ぐための防御策
        public async Task<IActionResult> Login(Account model) // 重い処理の終わりをじっと待たずに、次の仕事を進める仕組み
        {
            var user = _accountModel.Authenticate(model.Email, model.Password); // 入力されたメールアドレスとパスワードがデータベースと一致するかチェック

            if (user != null) // 認証に成功した場合の処理を始めます
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Name, user.Email)
                }; // ログインするユーザーの情報のリストを作成しています

                var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth"); // 作成した情報のリストをまとめ、「MyCookieAuth（ブラウザに情報を保存）」という認証方式の身分証明書を作成します

                await HttpContext.SignInAsync("MyCookieAuth", // 身分証明書を元に、実際のログイン処理を行います。ブラウザに認証用のクッキー
                    new ClaimsPrincipal(claimsIdentity)); // が発行され、以後ブラウザはログイン状態として認識されます

                HttpContext.Session.SetInt32("LoginUserId", user.Id); // サーバー側の一時保存領域に、ログインしたユーザーの IDを "LoginUserId" という名前で保存

                return RedirectToAction("Index", "Search"); // ログインが成功したので画面を検索画面へ遷移
            }

            ViewBag.Error = "メールアドレスまたはパスワードが違います。"; // 認証失敗した場合の処理
            return View(model); // 入力データを保持したまま再度ログイン画面を表示
        }

        [HttpGet]
        public IActionResult Register() => View(); // 新規会員登録画面に普通にアクセスされたとき、登録用の画面を表示します

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Account model) // フォームに入力された新規会員情報がmodelに格納
        {
            if (!ModelState.IsValid) // 入力チェックを行います
            {
                return View(model);
            }

            // 💡【追加】入力されたメールアドレスが、すでにデータベースに存在するかチェック
            // ※_context.Accountsテーブルの中に、model.Emailと同じデータがあるか判定します
            var isEmailExists = _context.Accounts.Any(a => a.Email == model.Email);

            if (isEmailExists)
            {
                // 💡【追加】もし既に存在していたら、メールアドレス項目に対してカスタムエラーを設定する
                ModelState.AddModelError("Email", "このメールアドレスは既に登録されています。");

                // 登録処理を進めずに、エラーメッセージを持たせたまま入力画面に戻る
                return View(model);
            }

            _accountModel.Register(model); // 入力チェックが問題なければデータベースに新しいユーザーを登録

            return RedirectToAction("Login"); // 登録が完了したので、ログイン画面へ画面をリダイレクト
        }

        public async Task<IActionResult> Logout() // ログアウト処理を行うアクション
        {
            await HttpContext.SignOutAsync("MyCookieAuth"); // クッキー認証のログアウト処理を行います
            HttpContext.Session.Clear(); // ログイン時にサーバー側に保存したデータをすべて削除

            return RedirectToAction("Login"); // ログアウトが完了したので、ログイン画面へ
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id) // アカウント削除（退会）処理を行うアクション
        {
            // 1. セッションから、今操作している人のIDを取り出す
            int? currentLoginUserId = HttpContext.Session.GetInt32("LoginUserId");

            // 2. データベースからアカウントを消す（モデルを呼び出す）
            bool isDeleted = _accountModel.DeleteAccount(id);

            if (isDeleted)
            {
                // 3. 消したIDが「自分自身」だったら
                if (currentLoginUserId == id)
                {
                    // 💡 すでに上にある「Logout」の処理へ横流しして、クッキーとセッションを安全に消してからログイン画面へ飛ばす
                    return RedirectToAction("Logout");
                }
            }

            // 自分以外（管理者が他の人を消したなど）なら、ユーザー一覧画面（検索画面）に戻す
            return RedirectToAction("Index", "Search");
        }
    }
}
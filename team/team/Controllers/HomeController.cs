using Microsoft.AspNetCore.Mvc; // ASP.NET Core MVCの基本機能（ControllerやIActionResultなど）を使うための名前空間
using System.Diagnostics; // プロセスの追跡やデバッグに使う機能（Activityクラスなど）を提供する名前空間
using team.Models; // エラー表示用モデル（ErrorViewModel）などが定義されている名前空間

namespace team.Controllers // このクラスが所属する名前空間（コントローラー層）の定義
{
    // Webサイトの基本ページ（ホーム、プライバシー、エラーなど）を制御するコントローラークラス
    public class HomeController : Controller
    {
        // Webサイトのトップページ（通常は「/」または「/Home/Index」）を表示するためのGETアクション
        public IActionResult Index()
        {
            return View(); // 対応するIndexビュー（HTMLテンプレート）をそのままレンダリングしてブラウザに返す
        }

        // プライバシーポリシーページ（「/Home/Privacy」）を表示するためのGETアクション
        public IActionResult Privacy()
        {
            return View(); // 対応するPrivacyビュー（HTMLテンプレート）をそのままレンダリングしてブラウザに返す
        }

        // エラーが発生した際に、エラー詳細画面を表示するためのアクション
        // [ResponseCache]属性：エラー画面がブラウザやサーバーにキャッシュ（一時保存）されないように厳格に設定している
        // Duration = 0（有効期限0秒）、Location = None（どこにもキャッシュしない）、NoStore = true（保存を禁止）
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // エラーを特定するための「リクエストID」をモデルに詰め込んでViewに渡す
            // Activity.Current?.Id があればそれを使い、無ければ Webサーバーが発行した一意の識別子（HttpContext.TraceIdentifier）を使用する
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
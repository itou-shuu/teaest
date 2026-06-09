using Microsoft.AspNetCore.Mvc; // ASP.NET Core MVCの基本機能（ControllerやIActionResultなど）を使うための名前空間
using team.Data; // データベースコンテキスト（ApplicationDbContext）が定義されている名前空間
using team.Models; // ビューモデル（EnemyDetailViewModelなど）が定義されている名前空間
using Microsoft.AspNetCore.Authorization; // 認証・認可機能（[Authorize]属性など）を使うための名前空間
using team.Entities; // EnemyDetailエンティティを使うために追加
using System.Security.Claims; // ログイン中のユーザーID（Claim）を取得するために追加

namespace team.Controllers // このクラスが所属する名前空間の定義
{
    [Authorize(AuthenticationSchemes = "MyCookieAuth")] // "MyCookieAuth"というクッキー認証を必須にする（未ログインならアクセス拒否）
    public class EnemyDetailController : Controller // Controllerクラスを継承した、対戦相手の詳細情報を管理するコントローラー
    {
        private readonly EnemyDetailModel _enemyDetailModel; // 詳細情報のビジネスロジックをまとめたモデルクラスのプライベート変数
        private readonly ApplicationDbContext _context; // データベース接続を保持するプライベート変数

        public EnemyDetailController(ApplicationDbContext context) // コンストラクタ：コントローラーが生成されるときに、DBコンテキストを受け取る
        {
            _context = context; // 受け取ったDBコンテキストをクラス内の変数に保存
            _enemyDetailModel = new EnemyDetailModel(context); // DBコンテキストを渡して、EnemyDetailModelという設計図を基に生成
        }

        // ログイン中のユーザーIDを取得するための共通プロパティ
        private int LoginUserId
        {
            get
            {
                var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                return int.TryParse(userIdClaim, out var id) ? id : 0;
            }
        }

        // 指定された対戦相手が「自分が登録したものか」チェックするメソッド
        private bool IsOwnerOfEnemy(int enemyId)
        {
            var enemy = _context.Enemies.FirstOrDefault(e => e.Id == enemyId);
            if (enemy != null && enemy.UserId == LoginUserId)
            {
                return true; // 自分のデータ
            }
            return false; // 他人のデータ
        }

        // =================================================================
        // 1. 詳細情報の管理・編集画面（Manage）を表示するための処理
        // =================================================================
        [HttpGet]
        public IActionResult Manage(int enemyId)
        {
            // 💡【修正ポイント】他人の対戦相手IDをURLに入力してのぞき見しようとした場合
            if (!IsOwnerOfEnemy(enemyId))
            {
                // 💡 画面に表示するための警告メッセージをセットして、安全に「対戦相手検索（一覧）」画面に押し戻す！
                TempData["ErrorMessage"] = "指定された対戦相手のデータを閲覧・編集する権限はありません！";
                return RedirectToAction("Index", "Search");
            }

            // 指定された対戦相手IDの詳細情報を取得する
            var detail = _enemyDetailModel.GetOrCreateDetail(enemyId);
            var enemy = _enemyDetailModel.FindEnemy(enemyId);

            if (enemy == null)
            {
                return NotFound();
            }

            // ビューモデルにデータを詰め替える
            var viewModel = new EnemyDetailViewModel
            {
                Id = detail.Id,
                EnemyId = detail.EnemyId,
                TeamName = enemy.TeamName,
                Achievement = detail.Achievement,
                MatchResult = detail.MatchResult,
                VideoContent = detail.VideoContent,
                WeakPoint = detail.WeakPoint,
                OtherInfo = detail.OtherInfo
            };

            viewModel.Achievement ??= string.Empty;
            viewModel.MatchResult ??= string.Empty;
            viewModel.VideoContent ??= string.Empty;
            viewModel.WeakPoint ??= string.Empty;
            viewModel.OtherInfo ??= string.Empty;

            return View(viewModel);
        }

        // =================================================================
        // 2. 編集画面から送信された詳細データを保存する処理
        // =================================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(EnemyDetailViewModel model)
        {
            // 💡保存処理（POST）のときも、他人のID宛てに不正送信されていないか徹底チェック
            if (!IsOwnerOfEnemy(model.EnemyId))
            {
                TempData["ErrorMessage"] = "他人の対戦相手データへの保存は許可されていません！";
                return RedirectToAction("Index", "Search");
            }

            if (ModelState.IsValid)
            {
                var detailEntity = new EnemyDetail
                {
                    Id = model.Id,
                    EnemyId = model.EnemyId,
                    Achievement = model.Achievement ?? string.Empty,
                    MatchResult = model.MatchResult ?? string.Empty,
                    VideoContent = model.VideoContent ?? string.Empty,
                    WeakPoint = model.WeakPoint ?? string.Empty,
                    OtherInfo = model.OtherInfo ?? string.Empty
                };

                _enemyDetailModel.SaveDetail(detailEntity);
                return RedirectToAction("Index", "Search");
            }

            return RedirectToAction("Manage", new { enemyId = model.EnemyId });
        }
    }
}
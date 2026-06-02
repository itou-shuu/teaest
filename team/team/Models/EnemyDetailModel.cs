using team.Data; // データベースコンテキスト（ApplicationDbContext）が定義されている名前空間
using team.Entities; // データベースのエンティティ（Enemyクラスなど）が定義されている名前空間

namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // 対戦相手の詳細情報（EnemyDetail）に関するデータベース操作やビジネスロジックを集約するクラス
    public class EnemyDetailModel
    {
        private readonly ApplicationDbContext _context; // データベースへの接続・操作を担当するコンテキスト変数の定義

        // コンストラクタ：このモデルクラスが作成されるときに、外部からDBコンテキストを受け取って変数に格納する
        public EnemyDetailModel(ApplicationDbContext context)
        {
            _context = context; // 受け取ったDB接続情報をクラス内の変数にセットする
        }

        // データの取得、または存在しない場合の新規作成（準備）処理
        // 引数として、対象の対戦相手ID（enemyId）を受け取る
        public EnemyDetail GetOrCreateDetail(int enemyId)
        {
            // まず、EnemyDetailsテーブルの中から、対戦相手ID（EnemyId）が一致する最初のレコードを検索する
            // 「??」はnull合体演算子：左側の検索結果がnull（データが存在しない）だった場合、右側の「new EnemyDetail...」を実行して返す
            return _context.EnemyDetails.FirstOrDefault(d => d.EnemyId == enemyId)
                   ?? new EnemyDetail { EnemyId = enemyId }; // 存在しなければ、対戦相手IDだけをセットした中身が空の新しいインスタンスを作って返す
        }

        // 対戦相手の基本情報を検索する処理
        // 引数として、対象の対戦相手ID（enemyId）を受け取る
        // 戻り値の「Enemy?」：データが見つからない場合は null を返す可能性があることを示している
        public Enemy? FindEnemy(int enemyId)
        {
            // Enemies（基本情報）テーブルの中から、主キー（Id）が引数の enemyId と一致する最初のデータを検索して返す
            return _context.Enemies.FirstOrDefault(e => e.Id == enemyId);
        }

        // データの保存（追加・更新）処理
        // 引数として、画面から送られてきた詳細データ（EnemyDetailオブジェクト）を受け取る
        public void SaveDetail(EnemyDetail detail)
        {
            // データのIdが0の場合（まだデータベースに保存されておらず、自動採番される前の新規データである場合）
            if (detail.Id == 0)
            {
                _context.EnemyDetails.Add(detail); // データベースのテーブルに、新しいレコードとして「追加対象」にセットする
            }
            // データのIdが0以外の場合（すでにデータベースに存在する既存データである場合）
            else
            {
                _context.EnemyDetails.Update(detail); // 該当するIDの既存レコードの内容を「更新対象」としてセット（上書き）する
            }
            _context.SaveChanges(); // 追加または更新の変更内容を、実際にデータベースへ反映して保存を確定させる
        }
    }
}
using team.Data; // データベースコンテキスト（ApplicationDbContext）が定義されている名前空間
using team.Models; // データの構造（EnemyDetailクラスなど）が定義されている名前空間

namespace team.Services // このクラスが所属する名前空間（ビジネスロジックやデータ操作を専門に行う「サービス層」）の定義
{
    // 対戦相手の詳細情報（EnemyDetail）に関するデータベース操作を専門に担当するサービスクラス
    public class EnemyDetailService
    {
        private readonly ApplicationDbContext _context; // データベースへの接続・操作を担当するコンテキスト変数の定義

        // コンストラクタ：このサービスが呼び出されるときに、DI（依存性注入）によってDBコンテキストを受け取って変数に格納する
        public EnemyDetailService(ApplicationDbContext context)
        {
            _context = context; // 受け取ったDB接続情報をクラス内のプライベート変数にセットする
        }

        // データの取得、またはデータが存在しない場合の新規作成（準備）処理
        // 引数として、対象の対戦相手ID（enemyId）を受け取る
        public EnemyDetail GetOrCreate(int enemyId)
        {
            // まず、EnemyDetailsテーブルの中から、対戦相手ID（EnemyId）が引数と一致する最初のレコードを検索する
            // 「??」はnull合体演算子：左側の検索結果がnull（データがまだ無い）だった場合、右側の「new EnemyDetail...」を実行して返す
            return _context.EnemyDetails.FirstOrDefault(d => d.EnemyId == enemyId)
                   ?? new EnemyDetail { EnemyId = enemyId }; // 存在しなければ、対戦相手IDだけをセットした中身が空の新しいインスタンスを生成して返す
        }

        // データの保存（追加、または更新）を自動で判別して実行する処理
        // 引数として、画面などから送られてきた詳細データ（EnemyDetailオブジェクト）を受け取る
        public void Save(EnemyDetail detail)
        {
            // データのIdが0の場合（まだデータベースに保存されたことがない、新規データである場合）
            if (detail.Id == 0)
            {
                _context.EnemyDetails.Add(detail); // データベースのテーブルに、新しいレコードとして「追加対象」にセットする
            }
            // データのIdが0以外の場合（すでにデータベースに存在する既存データである場合）
            else
            {
                _context.EnemyDetails.Update(detail); // 該当するIDの既存レコードの内容を「更新対象」としてセット（上書き）する
            }
            _context.SaveChanges(); // 追加、または更新の変更内容を、実際にデータベースへ反映して保存を確定させる
        }
    }
}
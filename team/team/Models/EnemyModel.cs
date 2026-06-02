using team.Data; // データベース接続クラス（ApplicationDbContext）を利用するための名前空間の読み込み
using team.Entities; // データベースのテーブルに対応するエンティティ（Enemyなど）を利用するための名前空間の読み込み

namespace team.Models // このクラスが所属する名前空間（ビジネスロジック・モデル層）の定義
{
    // 敵キャラクター（Enemy）に関するデータの取得や、追加・更新・削除などのデータベース操作を一手に引き受けるモデルクラス
    public class EnemyModel
    {
        // データベース操作を行うための心臓部（ApplicationDbContext）を保持するクラス内部専用の変数
        private readonly ApplicationDbContext _context;

        // クラスが生成されるときに実行され、外部からデータベース接続に必要な道具を受け取るコンストラクタ
        public EnemyModel(ApplicationDbContext context)
        {
            // 受け取ったデータベース操作の道具を、クラス全体で使い回せるように内部の変数に保存
            _context = context;
        }

        // 自分が登録した敵キャラクターの一覧を、検索キーワードに基づいて取得するメソッド
        public List<Enemy> GetMyEnemies(int userId, string searchString = "")
        {
            // まずは「データに紐づくUserIdが、操作しているユーザーのIDと一致するもの」という条件でデータベースへのクエリ（命令）を準備
            var query = _context.Enemies.Where(e => e.UserId == userId);

            // もし検索キーワードが空っぽ（nullまたは空文字）でなければ、さらに絞り込み条件を追加する
            if (!string.IsNullOrEmpty(searchString))
            {
                // 敵の名前、アルファベット名、チーム名、メモのいずれかにキーワードが含まれているものを対象に絞り込む
                query = query.Where(e => e.Name.Contains(searchString) ||
                                         e.AlphabetName.Contains(searchString) ||
                                         e.TeamName.Contains(searchString) ||
                                         e.Memo.Contains(searchString));
            }

            // 組み立てたすべての条件をここでデータベースに向けて実行し、合致したデータをリスト形式にして返す
            return query.ToList();
        }

        // 指定されたIDの敵データを1件だけ、他人のデータを盗み見られないよう安全に取得するメソッド（見つからない場合はnullを返す）
        public Enemy? GetByIdWithSecurity(int id, int userId)
        {
            // 指定された敵データのIDが一致し、かつ所有者（UserId）も自分のものである最初の1件を取得して返す
            return _context.Enemies.FirstOrDefault(e => e.Id == id && e.UserId == userId);
        }

        // データの「新規追加」か「既存データの更新」かを自動で判別してデータベースに保存（Upsert）するメソッド
        public void Upsert(Enemy enemy)
        {
            // もし受け取ったデータのIDが「0」であれば、それはまだデータベースに登録されていない新しいデータであると判断
            if (enemy.Id == 0)
            {
                // 新しい敵データとしてデータベースに追加（登録）する準備をする
                _context.Enemies.Add(enemy);
            }
            // IDが「0」以外（すでに番号が決まっている）であれば、それは過去に登録された既存のデータであると判断
            else
            {
                // 既存の敵データの内容を最新の状態に上書き（更新）する準備をする
                _context.Enemies.Update(enemy);
            }

            // 追加や更新のために準備した一連の変更内容を、ここで一括して実際のデータベースに反映（保存確定）させる
            _context.SaveChanges();
        }

        // 指定されたIDの敵データを、自分がその所有者である場合のみ安全に削除するメソッド
        public void DeleteIfOwner(int id, int userId)
        {
            // 削除したい敵データのIDが一致し、かつ自分の所有するデータ（UserIdが一致）であるかをデータベースから検索
            var enemy = _context.Enemies.FirstOrDefault(e => e.Id == id && e.UserId == userId);

            // 検索した結果、対象の敵データがちゃんと見つかった（自分の所有物であった）場合のみ処理を進める
            if (enemy != null)
            {
                // 見つかった敵データをデータベースから削除するための対象としてマークする
                _context.Enemies.Remove(enemy);

                // 削除の指示を実際のデータベースに反映させ、データを完全に削除（保存確定）する
                _context.SaveChanges();
            }
        }
    }
}
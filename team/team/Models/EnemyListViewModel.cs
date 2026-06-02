using team.Entities; // データベースのエンティティ（Enemyクラスなど）が定義されている名前空間

namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // 対戦相手データの一覧を画面（View）にまとめて受け渡すためのビューモデルクラス
    public class EnemyListViewModel
    {
        // 複数の対戦相手データ（Enemy）をまとめて保持するための読み取り専用・反復処理用のプロパティ
        // 「= new List<Enemy>();」によって初期化されており、データがゼロ件の場合でもnullエラー（NullReferenceException）が起きないよう安全に設計されています
        public IEnumerable<Enemy> Enemies { get; set; } = new List<Enemy>();
    }
}
namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // 対戦相手データの一覧画面などで、各行（1アイテム分）の表示に必要なデータだけを保持するクラス
    public class EnemyDisplayItem
    {
        // 対戦相手データを識別するための個別ID（詳細画面への遷移や編集・削除ボタンのリンク先として使用される）
        public int Id { get; set; }

        // 一覧に表示する対戦相手の「チーム名」（初期値として空文字を設定）
        public string TeamName { get; set; } = string.Empty;

        // 一覧に表示する対戦相手の「戦績・記録」初期値として空文字を設定
        public string Record { get; set; } = string.Empty;
    }
}
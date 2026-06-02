namespace team.Entities // このクラスが所属する名前空間（エンティティ層：データベースの構造を表すデータモデル）の定義
{
    // データベースの「Enemy」テーブルの1行（レコード）のデータを表すエンティティクラス
    public class Enemy
    {
        // 対戦相手データの識別子（データベース内で自動採番される主キー：Primary KeyとなるID）
        public int Id { get; set; }

        // この対戦相手データを登録したユーザーのID（AccountsテーブルのIdと紐づく外部キーとしての役割）
        public int UserId { get; set; }

        // 対戦相手の名前（初期値として空文字を設定。データベース上では文字列型の列になる）
        public string Name { get; set; } = string.Empty;

        // 対戦相手のアルファベット表記名（初期値として空文字を設定）
        public string AlphabetName { get; set; } = string.Empty;

        // 対戦相手が所属するチーム名（初期値として空文字を設定）
        public string TeamName { get; set; } = string.Empty;

        // 対戦成績や過去の記録（初期値として空文字を設定）
        public string Record { get; set; } = string.Empty;

        // 対戦相手に関するメモや特徴のテキスト（初期値として空文字を設定。データベース上では長文テキスト用の列になる）
        public string Memo { get; set; } = string.Empty;
    }
}
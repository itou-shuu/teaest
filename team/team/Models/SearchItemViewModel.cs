namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // 検索結果一覧画面で、ヒットした個々のデータを表示するために用意されたビューモデルクラス
    public class SearchItemViewModel
    {
        // 対戦相手データを一意に識別するための個別ID（詳細画面へのリンクや編集ボタンなどの遷移先IDとして使用）
        public int Id { get; set; }

        // 画面に表示する対戦相手の名前（初期値として空文字を設定）
        public string Name { get; set; } = string.Empty;

        // 画面に表示する対戦相手の所属チーム名（初期値として空文字を設定）
        public string TeamName { get; set; } = string.Empty;

        // 画面に表示するチーム名のアルファベット表記（初期値として空文字を設定）
        public string AlphabetName { get; set; } = string.Empty;

        // 画面に表示する対戦成績や記録（初期値として空文字を設定）
        public string Record { get; set; } = string.Empty;

        // 画面に表示する対戦相手のメモや特徴（初期値として空文字を設定。一覧に簡易説明として出す場合などに使用）
        public string Memo { get; set; } = string.Empty;
    }
}
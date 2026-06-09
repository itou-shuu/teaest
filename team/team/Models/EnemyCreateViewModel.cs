using System.ComponentModel.DataAnnotations; // 入力検証（バリデーション属性など）を行うための名前空間

namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // 対戦相手データの作成画面から送信されるデータを保持するクラス
    public class EnemyCreateViewModel
    {
        // 💡【修正ポイント①】もし新規登録画面に「名前欄」が本当に不要（チーム名だけでいい）なら、
        // 不整合の原因になるため、この Name プロパティは削除するかコメントアウトします。
        // public string Name { get; set; } = string.Empty; 

        [Required(ErrorMessage = "チーム名は必須入力です。")] // 未入力を禁止するバリデーション
        [StringLength(30, ErrorMessage = "チーム名は{1}文字以内で入力してください。")] // 最大文字数を30文字に制限する
        public string TeamName { get; set; } = string.Empty; // チーム名を保持するプロパティ

        [Required(ErrorMessage = "チーム名（アルファベット）は必須入力です。")] // 未入力を禁止するバリデーション
        [StringLength(50, ErrorMessage = "アルファベット名は{1}文字以内で入力してください。")] // 最大文字数を50文字に制限する
        // 💡【修正ポイント②】アルファベット欄への日本語入力をC#側でも完全に弾くためのガードレールを追加
        [RegularExpression(@"^[A-Za-z0-9\s]+$", ErrorMessage = "チーム名（アルファベット）は、半角英数字と半角スペースのみで入力してください。")]
        public string AlphabetName { get; set; } = string.Empty; // チーム名のアルファベット表記を保持するプロパティ

        // public string Record { get; set; } = string.Empty;

        // 💡【修正ポイント③】戦績を文字入力から「勝数」「敗数」の数値型に変更！
        [Required(ErrorMessage = "勝数は必須入力です。")]
        [Range(0, 999, ErrorMessage = "勝数は0〜{2}の範囲で入力してください。")]
        public int Wins { get; set; } = 0; // 勝数を保持するプロパティ

        [Required(ErrorMessage = "敗数は必須入力です。")]
        [Range(0, 999, ErrorMessage = "敗数は0〜{2}の範囲で入力してください。")]
        public int Losses { get; set; } = 0; // 敗数を保持するプロパティ

        // 💡【修正ポイント④】「詳細メモは必須じゃなくていいかも」を反映（?をつけてnullを許可）
        [StringLength(500, ErrorMessage = "メモ・特徴は{1}文字以内で入力してください。")] // 長文用の最大文字数を500文字に制限する
        public string? Memo { get; set; } // 対戦相手に関するメモや特徴のテキストを保持するプロパティ（空欄OK）
    }
}
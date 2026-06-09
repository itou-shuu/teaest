using System.ComponentModel.DataAnnotations;

namespace team.Models
{
    // 対戦相手データの「編集画面」から送信されるデータを保持するクラス
    public class EnemyEditViewModel
    {
        // 更新対象のデータを特定するためのID（編集時は必須）
        [Required]
        public int Id { get; set; }

        // 💡【修正ポイント①】新規登録画面に合わせて、不要な名前欄（Name）は削除しました！
        // public string Name { get; set; } = string.Empty; 

        [Required(ErrorMessage = "チーム名は必須入力です。")]
        [StringLength(30, ErrorMessage = "チーム名は{1}文字以内で入力してください。")]
        public string TeamName { get; set; } = string.Empty;

        [Required(ErrorMessage = "チーム名（アルファベット）は必須入力です。")]
        [StringLength(50, ErrorMessage = "アルファベット名は{1}文字以内で入力してください。")]
        // 💡 編集画面でも、C#側で日本語入力を完全にブロックするガードレールを追加
        [RegularExpression(@"^[A-Za-z0-9\s]+$", ErrorMessage = "チーム名（アルファベット）は、半角英数字と半角スペースのみで入力してください。")]
        public string AlphabetName { get; set; } = string.Empty;

        // ❌ 古い文字入力用のRecordは削除します
        // public string Record { get; set; } = string.Empty;

        // 💡【修正ポイント②】編集画面でも戦績を「勝数」「敗数」の数値型に変更！
        [Required(ErrorMessage = "勝数は必須入力です。")]
        [Range(0, 999, ErrorMessage = "勝数は0〜{2}の範囲で入力してください。")]
        public int Wins { get; set; } = 0;

        [Required(ErrorMessage = "敗数は必須入力です。")]
        [Range(0, 999, ErrorMessage = "敗数は0〜{2}の範囲で入力してください。")]
        public int Losses { get; set; } = 0;

        // 💡「詳細メモは必須じゃなくていいかも」を反映（?をつけてnullを許可）
        [StringLength(500, ErrorMessage = "メモ・特徴は{1}文字以内で入力してください。")]
        public string? Memo { get; set; }
    }
}
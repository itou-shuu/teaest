using System.ComponentModel.DataAnnotations; // 入力検証

namespace team.Models // このクラスが所属する名前の定義
{
    // 敵データの新規登録画面から送信される入力データを保持する
    public class EnemyCreateInputModel
    {
        // データの識別子
        public int Id { get; set; }

        public string? Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "チーム名は必須入力です。")] // 未入力での送信を禁止する
        [StringLength(30, ErrorMessage = "チーム名は{1}文字以内で入力してください。")] // 最大文字数を30文字に制限する
        public string TeamName { get; set; } = string.Empty; // チーム名を保持する

        [Required(ErrorMessage = "チーム名（アルファベット）は必須入力です。")] // 未入力を禁止するバリデーション
        [StringLength(50, ErrorMessage = "アルファベット名は{1}文字以内で入力してください。")] // 最大文字数を50文字に制限する
        public string AlphabetName { get; set; } = string.Empty; // チーム名のアルファベット表記を保持する

        [Required(ErrorMessage = "戦績は必須入力です。")] // 未入力を禁止するバリデーション
        [StringLength(20, ErrorMessage = "戦績は{1}文字以内で入力してください。")] // 最大文字数を20文字に制限する
        public string Record { get; set; } = string.Empty; // 対戦成績や記録を保持する

        [StringLength(500, ErrorMessage = "メモ・特徴は{1}文字以内で入力してください。")] // 長文用の最大文字数を500文字に制限する
        public string Memo { get; set; } = string.Empty; // 敵に関するメモや特徴のテキストを保持する
    }
}
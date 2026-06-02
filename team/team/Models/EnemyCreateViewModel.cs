using System.ComponentModel.DataAnnotations; // 入力検証（バリデーション属性など）を行うための名前空間

namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // 対戦相手データの作成（または表示・入力用）画面から送信されるデータを保持するクラス
    public class EnemyCreateViewModel
    {
        [Required(ErrorMessage = "名前は必須入力です。")] // 未入力（空っぽ）での送信を禁止するバリデーション
        [StringLength(30, ErrorMessage = "名前は{1}文字以内で入力してください。")] // 最大文字数を30文字に制限する
        public string Name { get; set; } = string.Empty; // 対戦相手の名前を保持するプロパティ

        [Required(ErrorMessage = "チーム名は必須入力です。")] // 未入力を禁止するバリデーション
        [StringLength(30, ErrorMessage = "チーム名は{1}文字以内で入力してください。")] // 最大文字数を30文字に制限する
        public string TeamName { get; set; } = string.Empty; // チーム名を保持するプロパティ

        [Required(ErrorMessage = "チーム名（アルファベット）は必須入力です。")] // 未入力を禁止するバリデーション
        [StringLength(50, ErrorMessage = "アルファベット名は{1}文字以内で入力してください。")] // 最大文字数を50文字に制限する
        public string AlphabetName { get; set; } = string.Empty; // チーム名のアルファベット表記を保持するプロパティ

        [Required(ErrorMessage = "戦績は必須入力です。")] // 未入力を禁止するバリデーション
        [StringLength(20, ErrorMessage = "戦績は{1}文字以内で入力してください。")] // 最大文字数を20文字に制限する
        public string Record { get; set; } = string.Empty; // 対戦成績や記録を保持するプロパティ

        // 必須属性（[Required]）がないため、未入力のままでも送信可能
        [StringLength(500, ErrorMessage = "メモ・特徴は{1}文字以内で入力してください。")] // 長文用の最大文字数を500文字に制限する
        public string Memo { get; set; } = string.Empty; // 対戦相手に関するメモや特徴のテキストを保持するプロパティ
    }
}
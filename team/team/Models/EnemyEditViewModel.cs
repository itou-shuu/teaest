using System.ComponentModel.DataAnnotations; // 入力検証（バリデーション属性など）を行うための名前空間
using team.Models; // （自分自身の名前空間ですが）他のモデルを参照する場合などに使用する名前空間
using team.Entities; // このコード内では直接使用していませんが、エンティティ層を扱うための名前空間

namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // 既存の敵データを編集（Edit）する画面から送信される入力データを保持するクラス
    public class EnemyEditViewModel
    {
        // どの敵データを更新するかを特定するために必須となる、データベース上の個別ID（主キー）
        public int Id { get; set; }

        // 敵の名前（?がついているためnullを許容。初期値として空文字を設定）
        public string? Name { get; set; } = string.Empty;

        // チーム名を保持するプロパティ（初期値は空文字。このモデルでは必須属性 [Required] がついていないのが特徴）
        public string TeamName { get; set; } = string.Empty;

        [Required(ErrorMessage = "チーム名（アルファベット）は必須入力です。")] // 未入力（空っぽ）での変更・送信を禁止するバリデーション
        [StringLength(50, ErrorMessage = "アルファベット名は{1}文字以内で入力してください。")] // 最大文字数を50文字に制限する（{1}には自動で50が入る）
        public string AlphabetName { get; set; } = string.Empty; // チーム名のアルファベット表記を保持するプロパティ

        [Required(ErrorMessage = "戦績は必須入力です。")] // 未入力（空っぽ）での変更・送信を禁止するバリデーション
        [StringLength(20, ErrorMessage = "戦績は{1}文字以内で入力してください。")] // 最大文字数を20文字に制限する（{1}には自動で20が入る）
        public string Record { get; set; } = string.Empty; // 対戦成績や記録を保持するプロパティ

        // 必須属性がないため、未入力（空文字）のままでも送信可能
        [StringLength(500, ErrorMessage = "メモ・特徴は{1}文字以内で入力してください。")] // 長文用の最大文字数を500文字に制限する（{1}には自動で500が入る）
        public string Memo { get; set; } = string.Empty; // 敵に関するメモや特徴のテキストを保持するプロパティ
    }
}
using System.ComponentModel.DataAnnotations; // 入力検証やキー属性（[Key]など）を扱うための名前空間
namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // 敵データのより詳細な分析情報（成績、弱点など）を管理するクラス
    public class EnemyDetail
    {
        [Key] // このプロパティがデータベース内でデータを一意に識別するための「主キー（Primary Key）」であることを指定する属性
        public int Id { get; set; } // 詳細データ自身の個別ID

        public int EnemyId { get; set; } // 紐づく敵の基本データ（Enemy）のIDを指す外部キー的なプロパティ


        // [StringLength]：入力できる最大文字数を制限するバリデーション（検証）属性（{1}には自動で最大文字数が入る）
        // 型の後ろの「?」：データベースやプログラム上で、この項目が「空っぽ（null）」であることを許可する設定（以下すべて同様）
        [StringLength(100, ErrorMessage = "成績は{1}文字以内で入力してください。")]
        public string? Achievement { get; set; } // 過去の大会成績などの情報を保持するプロパティ（null許容）

        [StringLength(50, ErrorMessage = "勝敗は{1}文字以内で入力してください。")]
        public string? MatchResult { get; set; } // 直接対決の勝敗などを保持するプロパティ（null許容）

        [StringLength(200, ErrorMessage = "映像URLや内容は{1}文字以内で入力してください。")]
        public string? VideoContent { get; set; } // 参考になる試合のYouTubeリンクや映像内容のメモを保持するプロパティ（null許容）

        [StringLength(500, ErrorMessage = "弱点は{1}文字以内で入力してください。")]
        public string? WeakPoint { get; set; }    // 分析された敵の弱点や癖を保持するプロパティ（null許容）

        [StringLength(1000, ErrorMessage = "その他情報は{1}文字以内で入力してください。")]
        public string? OtherInfo { get; set; }    // 自由に入力できる対策用の備考メモを保持するプロパティ（null許容）
    }
}
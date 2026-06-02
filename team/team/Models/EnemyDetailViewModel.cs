using System.ComponentModel.DataAnnotations; // 入力検証（[StringLength]など）の属性機能を使うための名前空間

namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // 対戦相手の詳細情報を画面（View）に表示したり、画面からの入力を受け取ったりするためのビューモデルクラス
    public class EnemyDetailViewModel
    {
        // 詳細データそのものを識別するための個別ID（データベースの主キーに対応）
        public int Id { get; set; }

        // 紐づいている対戦相手の基本データ（Enemy）のID
        public int EnemyId { get; set; }

        // 画面に「〇〇チームの詳細情報」と表示するために用意された、チーム名（null許容プロパティ）
        public string? TeamName { get; set; }

        // [StringLength]：画面からの入力時に最大文字数を制限するバリデーション（{1}には自動で最大文字数が入る）
        // 型の後ろの「?」：未入力（null）のまま送信されてもエラーにしないための設定（以下すべて同様）
        [StringLength(100, ErrorMessage = "成績は{1}文字以内で入力してください。")]
        public string? Achievement { get; set; } // 大会成績などを保持するプロパティ（null許容）

        [StringLength(50, ErrorMessage = "勝敗は{1}文字以内で入力してください。")]
        public string? MatchResult { get; set; } // 直近の勝敗などを保持するプロパティ（null許容）

        [StringLength(200, ErrorMessage = "映像URLや内容は{1}文字以内で入力してください。")]
        public string? VideoContent { get; set; } // 参考動画のリンクや内容のメモを保持するプロパティ（null許容）

        [StringLength(500, ErrorMessage = "弱点は{1}文字以内で入力してください。")]
        public string? WeakPoint { get; set; } // 対戦相手の弱点や対策メモを保持するプロパティ（null許容）

        [StringLength(1000, ErrorMessage = "その他情報は{1}文字以内で入力してください。")]
        public string? OtherInfo { get; set; } // 自由に入力できるその他の備考欄を保持するプロパティ（null許容）
    }
}
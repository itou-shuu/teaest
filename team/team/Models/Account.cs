using System.ComponentModel.DataAnnotations; // 入力検証（バリデーション属性やデータ型指定）を行うための名前空間

namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // ユーザーのアカウント情報（メールアドレスやパスワードなど）を管理するクラス
    public class Account
    {
        // アカウントごとに一意に割り振られる、データベースの主キー（ID）
        public int Id { get; set; }

        [Required(ErrorMessage = "メールアドレスは必須入力です。")] // 空っぽでの入力を禁止するバリデーション
        [EmailAddress(ErrorMessage = "正しいメールアドレスの形式で入力してください（@が必要です）。")] // 正しいメールアドレスの形式（「@」やドメインの有無）かを自動チェックする属性
        public string Email { get; set; } = string.Empty; // メールアドレスを保持するプロパティ（初期値は空文字）

        [Required(ErrorMessage = "パスワードは必須入力です。")] // 空っぽでの入力を禁止するバリデーション
        // 文字数の範囲を制限するバリデーション（最大16文字、最小8文字に設定。{2}に最小値の8、{1}に最大値の16が自動で入る）
        [StringLength(16, MinimumLength = 8, ErrorMessage = "パスワードは{2}桁以上、{1}桁以内で入力してください。")]
        [DataType(DataType.Password)] // 画面（HTML）で入力する際に、文字がマスク（「●」や「＊」）されて非表示になるように指定する属性
        public string Password { get; set; } = string.Empty; // パスワード文字列を保持するプロパティ（初期値は空文字）
    }
}
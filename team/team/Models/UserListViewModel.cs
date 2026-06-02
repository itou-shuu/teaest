namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // ユーザー管理画面などで、ユーザーの一覧をリスト表示するために用意されたビューモデルクラス
    public class UserListViewModel
    {
        // ユーザーを識別するための個別ID（通常のC#の命名規則に従ったプロパティ）
        public int Id { get; set; }

        // 大文字表記のID（JavaScriptのライブラリや外部APIなど、大文字小文字を厳密に区別するシステムとの連携用に用意されたと推測されるプロパティ）
        public int ID { get; set; }

        // 明示的なユーザーID（「これがユーザーのIDである」とプログラム上で分かりやすくするためのプロパティ。上記3つには通常同じIDが入る）
        public int UserId { get; set; }

        // 画面に表示するユーザーの名前（初期値として空文字を設定）
        public string UserName { get; set; } = string.Empty;

        // ユーザーのメールアドレス（初期値として空文字を設定）
        public string Email { get; set; } = string.Empty;

        // システム内におけるユーザーの権限や役割（例：「Admin（管理者）」「User（一般ユーザー）」など。初期値として空文字を設定）
        public string Role { get; set; } = string.Empty;
    }
}
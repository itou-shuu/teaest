namespace team.Models // このクラスが所属する名前空間（モデル層）の定義
{
    // エラー画面（Error.cshtml）に、エラーの特定に必要な情報を渡すためのビューモデルクラス
    public class ErrorViewModel
    {
        // エラーが発生した際のリクエストを一意に識別するためのID（「?」がついているためnullを許容）
        // Webブラウザからの1回ごとの要求（リクエスト）ごとにサーバー側で発行される識別子などが格納されます
        public string? RequestId { get; set; }

        // 画面上にリクエストIDを表示するかどうかを判定する、読み取り専用のブール型（true/false）プロパティ
        // 「=>」はラムダ式：RequestId が null（空っぽ）でもなく、空文字（""）でもない場合に true を返し、空なら false を返します
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
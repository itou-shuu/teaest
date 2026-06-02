using System.ComponentModel.DataAnnotations;

namespace team.Models
{
    public class EnemyDetailViewModel
    {
        public int Id { get; set; }
        public int EnemyId { get; set; }

        public string? TeamName { get; set; }

        [StringLength(100, ErrorMessage = "成績は{1}文字以内で入力してください。")]
        public string? Achievement { get; set; }

        [StringLength(50, ErrorMessage = "勝敗は{1}文字以内で入力してください。")]
        public string? MatchResult { get; set; }

        [StringLength(200, ErrorMessage = "映像URLや内容は{1}文字以内で入力してください。")]
        public string? VideoContent { get; set; }

        [StringLength(500, ErrorMessage = "弱点は{1}文字以内で入力してください。")]
        public string? WeakPoint { get; set; }

        [StringLength(1000, ErrorMessage = "その他情報は{1}文字以内で入力してください。")]
        public string? OtherInfo { get; set; }
    }
}
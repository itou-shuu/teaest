using System.ComponentModel.DataAnnotations;

namespace team.wwwroot.Models
{
    public class EnemyDetail
    {
        [Key]
        public int Id { get; set; }
        public int EnemyId { get; set; } // EnemyモデルのIdと紐付け
        public string? Achievement { get; set; } // 成績
        public string? MatchResult { get; set; } // 勝敗
        public string? VideoContent { get; set; } // 映像
        public string? WeakPoint { get; set; }    // 弱点
        public string? OtherInfo { get; set; }    // その他
    }
}
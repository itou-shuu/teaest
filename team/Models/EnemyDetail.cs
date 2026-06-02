using System.ComponentModel.DataAnnotations;
using System.Linq;
using team.Data;

namespace team.Models
{
    public class EnemyDetail
    {
        [Key]
        public int Id { get; set; }

        public int EnemyId { get; set; }


        [StringLength(100, ErrorMessage = "成績は{1}文字以内で入力してください。")]
        public string? Achievement { get; set; } // 成績

        [StringLength(50, ErrorMessage = "勝敗は{1}文字以内で入力してください。")]
        public string? MatchResult { get; set; } // 勝敗

        [StringLength(200, ErrorMessage = "映像URLや内容は{1}文字以内で入力してください。")]
        public string? VideoContent { get; set; } // 映像

        [StringLength(500, ErrorMessage = "弱点は{1}文字以内で入力してください。")]
        public string? WeakPoint { get; set; }    // 弱点

        [StringLength(1000, ErrorMessage = "その他情報は{1}文字以内で入力してください。")]
        public string? OtherInfo { get; set; }    // その他


        public static EnemyDetail GetOrCreate(ApplicationDbContext context, int enemyId)
        {
            return context.EnemyDetails.FirstOrDefault(d => d.EnemyId == enemyId)
                   ?? new EnemyDetail { EnemyId = enemyId };
        }

        public void Save(ApplicationDbContext context)
        {
            if (this.Id == 0)
            {
                context.EnemyDetails.Add(this);
            }
            else
            {
                context.EnemyDetails.Update(this);
            }
            context.SaveChanges();
        }
    }
}
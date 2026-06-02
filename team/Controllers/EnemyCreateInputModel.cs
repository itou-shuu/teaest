using System.ComponentModel.DataAnnotations;
using team.Models;   
using team.Entities;
namespace team.Models
{
    public class EnemyCreateInputModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "名前は必須入力です。")]
        [StringLength(30, ErrorMessage = "名前は{1}文字以内で入力してください。")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "チーム名は必須入力です。")]
        [StringLength(30, ErrorMessage = "チーム名は{1}文字以内で入力してください。")]
        public string TeamName { get; set; } = string.Empty;

        [Required(ErrorMessage = "チーム名（アルファベット）は必須入力です。")]
        [StringLength(50, ErrorMessage = "アルファベット名は{1}文字以内で入力してください。")]
        public string AlphabetName { get; set; } = string.Empty;

        [Required(ErrorMessage = "戦績は必須入力です。")]
        [StringLength(20, ErrorMessage = "戦績は{1}文字以内で入力してください。")]
        public string Record { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "メモ・特徴は{1}文字以内で入力してください。")]
        public string Memo { get; set; } = string.Empty;
    }
}
namespace team.Entities
{
    public class Enemy
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AlphabetName { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;
        public string Record { get; set; } = string.Empty;
        public string Memo { get; set; } = string.Empty;
    }
}
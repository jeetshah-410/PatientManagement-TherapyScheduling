namespace AyurSutra.API.Entities
{
    public class ProgressRecord
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string Notes { get; set; } = string.Empty;
        public int Rating { get; set; } 

        // Foreign Key
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}

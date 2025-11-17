namespace AyurSutra.API.Entities
{
    public class Session
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }

        public string Status { get; set; } = "Scheduled";
        public string Notes { get; set; } = string.Empty;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int TherapyId { get; set; }
        public Therapy Therapy { get; set; } = null!;
    }
}

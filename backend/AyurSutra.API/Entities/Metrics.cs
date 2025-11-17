namespace AyurSutra.API.Entities
{
    public class Metrics
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Value { get; set; }
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    }
}

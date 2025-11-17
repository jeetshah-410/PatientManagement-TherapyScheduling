using Microsoft.EntityFrameworkCore;

namespace AyurSutra.API.Entities
{
    public class Therapy
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        [Precision(18, 2)]
        public decimal Cost { get; set; }


        // Navigation
        public ICollection<Session> Sessions { get; set; } = new List<Session>();
    }
}

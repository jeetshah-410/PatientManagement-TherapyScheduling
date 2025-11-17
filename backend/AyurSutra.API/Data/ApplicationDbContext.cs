using Microsoft.EntityFrameworkCore;
using AyurSutra.API.Entities;

namespace AyurSutra.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Therapy> Therapies { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<ProgressRecord> ProgressRecords { get; set; }
        public DbSet<Metrics> Metrics { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        
    }
}

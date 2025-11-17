using AyurSutra.API.Data;
using AyurSutra.API.Entities;
using Microsoft.AspNetCore.Identity;

namespace AyurSutra.API.Data.Seed
{
    public static class DbSeeder
    {
        public static async Task SeedAdmin(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var hasher = new PasswordHasher<User>();

            if (!context.Users.Any(u => u.Email == "admin@ayursutra.com"))
            {
                var admin = new User
                {
                    FullName = "System Admin",
                    Email = "admin@ayursutra.com",
                    Role = "Admin"
                };

                admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");

                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }
        }
    }
}

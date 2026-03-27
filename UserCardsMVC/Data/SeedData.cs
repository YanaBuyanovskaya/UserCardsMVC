using UserCardsMVC.Models;

namespace UserCardsMVC.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            if (db.Users.Any()) return;

            var now = DateTime.UtcNow;

            db.Users.AddRange(
                new UserProfile
                {
                    Nickname = "YanaDev",
                    Status = "Learning C# and Azure",
                    BirthDate = new DateTime(2000, 08, 21),
                    RegisteredAt = now.AddDays(-40),
                    LastLoginAt = now.AddHours(-2)
                },
                new UserProfile
                {
                    Nickname = "Cloudd",
                    Status = "Deploying my first app",
                    BirthDate = new DateTime(2003, 01, 29),
                    RegisteredAt = now.AddDays(-15),
                    LastLoginAt = now.AddHours(-1),
                },
                new UserProfile
                {
                    Nickname = "MVC_Mast",
                    Status = "Building MVC projects",
                    BirthDate = new DateTime(1999, 04, 12),
                    RegisteredAt = now.AddDays(-127),
                    LastLoginAt = now.AddHours(-20),
                }
                );

            db.SaveChanges();
        }
    }
}

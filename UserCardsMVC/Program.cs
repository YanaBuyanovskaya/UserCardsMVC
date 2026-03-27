using Microsoft.EntityFrameworkCore;
using UserCardsMVC.Data;
using UserCardsMVC.Models;

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.Migrate();

                if(!db.Users.Any())
                {
                    db.Users.AddRange(
                        new UserProfile{
                            Nickname = "yana_dev", Status="Online",
                            BirthDate = new DateTime(2004, 6, 10),
                            RegisteredAt = DateTime.UtcNow.AddDays(-30),
                            LastLoginAt = DateTime.UtcNow.AddMinutes(-5)
                        },
                        new UserProfile
                        {
                            Nickname = "alex", Status="Busy",
                            BirthDate = new DateTime(2002, 11, 2),
                            RegisteredAt = DateTime.UtcNow.AddDays(-130),
                            LastLoginAt = DateTime.UtcNow.AddMinutes(-1)
                        },
                        new UserProfile
                        {
                            Nickname = "kate", Status="Away",
                            BirthDate = new DateTime(2001, 1, 15),
                            RegisteredAt = DateTime.UtcNow.AddDays(-300),
                            LastLoginAt = DateTime.UtcNow.AddMinutes(-50)
                        }
                    );
                    db.SaveChanges();
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        


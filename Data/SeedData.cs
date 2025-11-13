using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UNKNOWN_BLOGS.Models;

namespace UNKNOWN_BLOGS.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var context = serviceProvider.GetRequiredService<AppDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            await context.Database.EnsureCreatedAsync();

            // Create admin role if it doesn't exist
            string adminRole = "Admin";
            if (!await roleManager.RoleExistsAsync(adminRole))
            {
                await roleManager.CreateAsync(new IdentityRole(adminRole));
            }

            // Create admin user if it doesn't exist
            string adminEmail = "admin@unknown.com";
            string adminPassword = "AA@@@111###"; // meets password requirements
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new AppUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, adminRole);
                }
            }

            // Seed initial posts if none exist
            if (!context.Posts.Any())
            {
                var posts = new List<Post>
                {
                    new Post
                    {
                        Title = "Welcome to UNKNØWN BLOGS",
                        Body = "This is your space to share your thoughts and ideas — dive into the unknown!",
                        CreatedAt = DateTime.Now
                    },
                    new Post
                    {
                        Title = "Dark Mode Vibes 🌙",
                        Body = "Sleek neon cyan accents and a dark background — perfect for creative night owls.",
                        CreatedAt = DateTime.Now
                    },
                    new Post
                    {
                        Title = "Let’s Talk Code 💻",
                        Body = "Whether you’re new or experienced, every line of code tells a story!",
                        CreatedAt = DateTime.Now
                    }
                };

                await context.Posts.AddRangeAsync(posts);
                await context.SaveChangesAsync();

                // Seed comments
                var comments = new List<Comment>
                {
                    new Comment { Body = "Love the design!", AuthorName = "Visitor1", CreatedAt = DateTime.Now, PostId = posts[0].Id },
                    new Comment { Body = "Dark mode looks amazing!", AuthorName = "Visitor2", CreatedAt = DateTime.Now, PostId = posts[1].Id },
                    new Comment { Body = "Can’t wait to start posting!", AuthorName = "Visitor3", CreatedAt = DateTime.Now, PostId = posts[2].Id }
                };

                await context.Comments.AddRangeAsync(comments);
                await context.SaveChangesAsync();
            }
        }
    }
}

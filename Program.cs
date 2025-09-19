using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using CodeFirst1.Data;
using CodeFirst1.Models;

namespace CodeFirst1
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Build configuration
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Create service collection and add services
            var services = new ServiceCollection();
            
            // Add DbContext
            services.AddDbContext<PatikaSecondDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // Add logging
            services.AddLogging(builder => builder.AddConsole());

            // Build service provider
            var serviceProvider = services.BuildServiceProvider();

            try
            {
                // Get DbContext from service provider
                using var scope = serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<PatikaSecondDbContext>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

                logger.LogInformation("Creating database if it doesn't exist...");
                
                // Ensure database is created
                await context.Database.EnsureCreatedAsync();
                
                logger.LogInformation("Database created successfully!");

                // Add sample data
                if (!context.Users.Any())
                {
                    logger.LogInformation("Adding sample data...");
                    
                    var user1 = new User
                    {
                        Username = "johndoe",
                        Email = "john@example.com"
                    };

                    var user2 = new User
                    {
                        Username = "janedoe",
                        Email = "jane@example.com"
                    };

                    context.Users.AddRange(user1, user2);
                    await context.SaveChangesAsync();

                    var post1 = new Post
                    {
                        Title = "First Post",
                        Content = "This is my first post!",
                        UserId = user1.Id
                    };

                    var post2 = new Post
                    {
                        Title = "Another Post",
                        Content = "This is another post by John.",
                        UserId = user1.Id
                    };

                    var post3 = new Post
                    {
                        Title = "Jane's Post",
                        Content = "Hello from Jane!",
                        UserId = user2.Id
                    };

                    context.Posts.AddRange(post1, post2, post3);
                    await context.SaveChangesAsync();

                    logger.LogInformation("Sample data added successfully!");
                }

                // Display data
                logger.LogInformation("Fetching users and their posts...");
                
                var usersWithPosts = await context.Users
                    .Include(u => u.Posts)
                    .ToListAsync();

                foreach (var user in usersWithPosts)
                {
                    Console.WriteLine($"User: {user.Username} ({user.Email})");
                    foreach (var post in user.Posts)
                    {
                        Console.WriteLine($"  - Post: {post.Title} - {post.Content}");
                    }
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
            }
            finally
            {
                serviceProvider.Dispose();
            }
        }
    }
}

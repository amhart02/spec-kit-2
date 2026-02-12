using BucketList.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BucketList.Web.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync(cancellationToken);

        if (!await context.Ideas.AnyAsync(cancellationToken))
        {
            var ideas = new List<Idea>
            {
                new() { Title = "Visit the Northern Lights", Category = "Travel", Description = "See the aurora in Iceland or Norway." },
                new() { Title = "Run a half marathon", Category = "Fitness", Description = "Train for and complete 13.1 miles." },
                new() { Title = "Learn a new language", Category = "Personal Growth", Description = "Reach conversational level in a new language." },
                new() { Title = "Take a pottery class", Category = "Creativity", Description = "Create your first handmade mug or bowl." },
                new() { Title = "Road trip along the coast", Category = "Travel", Description = "Plan a scenic coastal drive with stops." },
                new() { Title = "Start a gratitude journal", Category = "Mindfulness", Description = "Write three things you are grateful for weekly." },
                new() { Title = "Cook a signature dish", Category = "Lifestyle", Description = "Master a dish you can make for friends." },
                new() { Title = "Volunteer locally", Category = "Community", Description = "Give back with a local charity or event." }
            };

            context.Ideas.AddRange(ideas);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}

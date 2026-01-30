using backend.Data;
using backend.Seeds;
using Microsoft.AspNetCore.Identity;

namespace backend.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static async Task CreateSeedDataAsync(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;

            try
            {
                var context = services.GetRequiredService<ApplicationDbContext>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

                await DbInitializer.InitializeAsync(context, roleManager);
            }
            catch (Exception ex)
            {
                var logger = services.GetRequiredService<ILogger<IApplicationBuilder>>();
                logger.LogError(ex, "An error occurred while seeding the database.");
            }
        }
    }
}

using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.web.Extensions
{
    public static class WebApplicationRegistration
    {
        public static WebApplication MigrateDataBase (this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var DbContextService = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            if (DbContextService.Database.GetPendingMigrations().Any())
            {
                DbContextService.Database.Migrate();
            }
            return app;
        }

        public static WebApplication SeedDataBase(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var DataInitializer = scope.ServiceProvider.GetRequiredService<IDataIntializer>();
            DataInitializer.Initialize();
            return app;
        }
    }
}

using System.Threading.Tasks;
using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.DbContexts;
using E_Commerce.Persistence.IdentityData.DbContexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Web.Extensions
{
    public static class WebApplicationRegisteration
    {
        public static async Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
        {

            await using var Scope = app.Services.CreateAsyncScope();
            var dbContextServices = Scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var PendingMigrations = await dbContextServices.Database.GetPendingMigrationsAsync();
            if (PendingMigrations.Any())
               await dbContextServices.Database.MigrateAsync();

            return app;
        }
        public static async Task<WebApplication> MigrateDatabaseIdentityAsync(this WebApplication app)
        {

            await using var Scope = app.Services.CreateAsyncScope();
            var dbContextServices = Scope.ServiceProvider.GetRequiredService<StoreIdentityDbContext>();
            var PendingMigrations = await dbContextServices.Database.GetPendingMigrationsAsync();
            if (PendingMigrations.Any())
                await dbContextServices.Database.MigrateAsync();

            return app;
        }
        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {

            await using var Scope = app.Services.CreateAsyncScope();
            var dbContextServices = Scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var DataInitializerServices = Scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Default");
            await DataInitializerServices.InitializeAsync();
            return app;
        }
        public static async Task<WebApplication> SeedDatabaseIdentityAsync(this WebApplication app)
        {

            await using var Scope = app.Services.CreateAsyncScope();
            var dbContextServices = Scope.ServiceProvider.GetRequiredService<StoreIdentityDbContext>();
            var DataInitializerServices = Scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Identity");
            await DataInitializerServices.InitializeAsync();
            return app;
        }
      
       
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Persistence.Data.Configurations;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Persistence.Data.DbContexts
{
    public class StoreDbContext : DbContext     //IdentityDbContext
    {
        public StoreDbContext(DbContextOptions<StoreDbContext> options):base(options)
        {
          
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            //modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductConfiguration).Assembly); => في حالة انه ليس نفس البروجكت
        }

        #region DbSets
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBrand> ProductBrands { get; set; }
        public DbSet<ProductType>  ProductTypes { get; set; }
        #endregion
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Persistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        private readonly StoreDbContext _dbContext;

        public DataInitializer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task InitializeAsync()
        {
            try
            {
                var HasProducts = await _dbContext.Products.AnyAsync();
                var HasProductBrands = await _dbContext.ProductBrands.AnyAsync();
                var HasProductTypes = await _dbContext.ProductTypes.AnyAsync();

                if (HasProducts && HasProductBrands && HasProductTypes) return;

                if(!HasProductBrands)
                {
                   await SeedDataFromJsonAsync<ProductBrand, int>("brands.json", _dbContext.ProductBrands);
                }

                if (!HasProductTypes)
                {
                    await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbContext.ProductTypes);
                }
                await _dbContext.SaveChangesAsync();
                if (!HasProducts)
                {
                    await SeedDataFromJsonAsync<Product, int>("products.json", _dbContext.Products);
                }

               await _dbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while seeding  {ex.Message}");
            }
           
        }

        private async Task SeedDataFromJsonAsync<T,TKey>(string FileName , DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            //D:\الدورات\دبلومة الفول ستاك\bakend\Eng Mostafa Hany\الاسيمنت\C44-G02-API\E Commerce.Web Solution\E Commerce.Persistence\Data\DataSeed\JSONFiles\brands.json

            var FilePath = @$"..\E Commerce.Persistence\Data\DataSeed\JSONFiles\{FileName}";

            if(!File.Exists(FilePath)) throw new FileNotFoundException($"File {FileName} was not found.");

            try
            {
                using var dataStream = File.OpenRead(FilePath);
                var data = await JsonSerializer.DeserializeAsync<List<T>>(dataStream, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (data != null)
                {
                  await  dbset.AddRangeAsync(data);
                }
            }
            catch (Exception ex)
            {
               
                Console.WriteLine($"Error while seeding data from {FileName}: {ex.Message}");
            }
        }
    }
}

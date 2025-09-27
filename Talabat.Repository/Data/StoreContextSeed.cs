using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Talabat.core.Entities;
using Talabat.core.Entities.Order_Aggregate;

namespace Talabat.Repository.Data
{
    public static class StoreContextSeed
    { 
        //seeding
        public static async Task SeedAsync(StoreContext dbContext)
        {
            if (!dbContext.ProductBrands.Any()) 
            {
                var BrandsData = File.ReadAllText("../Talabat.Repository/Data/DataSeed/brands.json");
                var Brands = JsonSerializer.Deserialize<List<ProductBrand>>(BrandsData);
                if (Brands?.Count > 0)//(Brands is not null && Brands.Count >0 ) ,(Brands{Count: >0})
                {
                    await dbContext.Set<ProductBrand>().AddRangeAsync(Brands);
                    await dbContext.SaveChangesAsync();
                }

            }
            if (!dbContext.ProductTypes.Any())
            {
                //Seeding Types 
                var TypesData = File.ReadAllText("../Talabat.Repository/Data/DataSeed/types.json");
                var Types = JsonSerializer.Deserialize<List<ProductType>>(TypesData);
                if (Types?.Count > 0)
                {
                    await dbContext.Set<ProductType>().AddRangeAsync(Types);
                    await dbContext.SaveChangesAsync();
                }
            }
            if (!dbContext.Prodcuts.Any())
            {
                //Seeding Products 
                var ProductsData = File.ReadAllText("../Talabat.Repository/Data/DataSeed/products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(ProductsData);
                if (products?.Count > 0)
                {
                    await dbContext.Set<Product>().AddRangeAsync(products);
                    await dbContext.SaveChangesAsync();
                }
            }
            if (!dbContext.DeliveryMethods.Any())
            {
                //Seeding Delivery Methods 
                var dmData = File.ReadAllText("../Talabat.Repository/Data/DataSeed/delivery.json");
                var deliveryMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(dmData);
                if (deliveryMethods?.Count > 0)
                {
                    await dbContext.Set<DeliveryMethod>().AddRangeAsync(deliveryMethods);
                    await dbContext.SaveChangesAsync();
                }
            }

        }
    }
}

using ApparelStore.Core.Entities;
using ApparelStore.Infrastructure.Data;
using Bogus;
using Microsoft.AspNetCore.Identity;

namespace ApparelStore.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedDataAsync(ApparelStoreDbContext context, UserManager<User> userManager)
    {
        // Check if data already exists
        if (context.Products.Any())
            return;

        // Seed Categories
        var categories = new List<Category>
        {
            new Category { Id = 1, Name = "Men's Clothing", Slug = "mens-clothing", DisplayOrder = 1 },
            new Category { Id = 2, Name = "Women's Clothing", Slug = "womens-clothing", DisplayOrder = 2 },
            new Category { Id = 3, Name = "Kids' Clothing", Slug = "kids-clothing", DisplayOrder = 3 },
            new Category { Id = 4, Name = "Accessories", Slug = "accessories", DisplayOrder = 4 },
            new Category { Id = 5, Name = "T-Shirts", Slug = "t-shirts", ParentCategoryId = 1, DisplayOrder = 1 },
            new Category { Id = 6, Name = "Jeans", Slug = "jeans", ParentCategoryId = 1, DisplayOrder = 2 },
            new Category { Id = 7, Name = "Dresses", Slug = "dresses", ParentCategoryId = 2, DisplayOrder = 1 },
            new Category { Id = 8, Name = "Tops", Slug = "tops", ParentCategoryId = 2, DisplayOrder = 2 },
            new Category { Id = 9, Name = "Shoes", Slug = "shoes", ParentCategoryId = 4, DisplayOrder = 1 },
            new Category { Id = 10, Name = "Bags", Slug = "bags", ParentCategoryId = 4, DisplayOrder = 2 }
        };
        context.Categories.AddRange(categories);

        // Generate Users
        var users = new List<User>();
        var userFaker = new Faker<User>()
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.Email, (f, u) => f.Internet.Email(u.FirstName, u.LastName))
            .RuleFor(u => u.UserName, (f, u) => u.Email)
            .RuleFor(u => u.EmailConfirmed, true)
            .RuleFor(u => u.CreatedAt, f => f.Date.Past(2));

        for (int i = 0; i < 100; i++)
        {
            var user = userFaker.Generate();
            await userManager.CreateAsync(user, "Password123!");
            users.Add(user);
        }
        await context.SaveChangesAsync();

        // Generate Products
        var brands = new[] { "Nike", "Adidas", "Puma", "Zara", "H&M", "Gap", "Levi's", "Calvin Klein", "Tommy Hilfiger", "Ralph Lauren" };
        var genders = new[] { "Men", "Women", "Unisex", "Kids" };
        var sizes = new[] { "XS", "S", "M", "L", "XL", "XXL" };
        var colors = new Dictionary<string, string>
        {
            { "Black", "#000000" },
            { "White", "#FFFFFF" },
            { "Red", "#FF0000" },
            { "Blue", "#0000FF" },
            { "Green", "#008000" },
            { "Navy", "#000080" },
            { "Gray", "#808080" },
            { "Beige", "#F5F5DC" }
        };

        var productFaker = new Faker<Product>()
            .RuleFor(p => p.Name, f => $"{f.Commerce.ProductName()} {f.Commerce.ProductAdjective()}")
            .RuleFor(p => p.Description, f => f.Commerce.ProductDescription())
            .RuleFor(p => p.Brand, f => f.PickRandom(brands))
            .RuleFor(p => p.Price, f => f.Random.Decimal(19.99m, 299.99m))
            .RuleFor(p => p.SalePrice, (f, p) => f.Random.Bool(0.3f) ? p.Price * 0.8m : (decimal?)null)
            .RuleFor(p => p.SKU, f => f.Commerce.Ean13())
            .RuleFor(p => p.Barcode, f => f.Commerce.Ean13())
            .RuleFor(p => p.Material, f => f.PickRandom("Cotton", "Polyester", "Wool", "Silk", "Denim", "Leather", "Cotton Blend"))
            .RuleFor(p => p.CareInstructions, f => "Machine wash cold, tumble dry low")
            .RuleFor(p => p.Gender, f => f.PickRandom(genders))
            .RuleFor(p => p.CategoryId, f => f.PickRandom(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }))
            .RuleFor(p => p.AverageRating, f => f.Random.Double(3.5, 5.0))
            .RuleFor(p => p.ReviewCount, f => f.Random.Int(0, 100))
            .RuleFor(p => p.IsActive, true)
            .RuleFor(p => p.CreatedAt, f => f.Date.Past(1));

        var products = productFaker.Generate(500);
        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        // Generate Product Variants
        var productVariants = new List<ProductVariant>();
        foreach (var product in products)
        {
            var numColors = new Random().Next(1, 4);
            var productColors = colors.OrderBy(x => Guid.NewGuid()).Take(numColors).ToList();

            foreach (var color in productColors)
            {
                foreach (var size in sizes.Take(new Random().Next(3, 6)))
                {
                    productVariants.Add(new ProductVariant
                    {
                        ProductId = product.Id,
                        Size = size,
                        Color = color.Key,
                        ColorHex = color.Value,
                        StockQuantity = new Random().Next(0, 100)
                    });
                }
            }
        }
        context.ProductVariants.AddRange(productVariants);

        // Generate Product Images
        var productImages = new List<ProductImage>();
        foreach (var product in products)
        {
            var numImages = new Random().Next(1, 5);
            for (int i = 0; i < numImages; i++)
            {
                productImages.Add(new ProductImage
                {
                    ProductId = product.Id,
                    ImageUrl = $"https://picsum.photos/seed/{product.Id}-{i}/800/1000",
                    AltText = product.Name,
                    DisplayOrder = i,
                    IsPrimary = i == 0
                });
            }
        }
        context.ProductImages.AddRange(productImages);

        // Generate Reviews
        var reviews = new List<Review>();
        var reviewFaker = new Faker<Review>()
            .RuleFor(r => r.ProductId, f => f.PickRandom(products).Id)
            .RuleFor(r => r.UserId, f => f.PickRandom(users).Id)
            .RuleFor(r => r.Rating, f => f.Random.Int(3, 5))
            .RuleFor(r => r.Title, f => f.Lorem.Sentence(3, 5))
            .RuleFor(r => r.Comment, f => f.Lorem.Paragraph())
            .RuleFor(r => r.IsVerifiedPurchase, f => f.Random.Bool(0.7f))
            .RuleFor(r => r.CreatedAt, f => f.Date.Past(1));

        reviews = reviewFaker.Generate(1000);
        context.Reviews.AddRange(reviews);

        // Generate Addresses for users
        var addresses = new List<Address>();
        var addressFaker = new Faker<Address>()
            .RuleFor(a => a.UserId, f => f.PickRandom(users).Id)
            .RuleFor(a => a.FirstName, f => f.Name.FirstName())
            .RuleFor(a => a.LastName, f => f.Name.LastName())
            .RuleFor(a => a.Street, f => f.Address.StreetAddress())
            .RuleFor(a => a.Street2, f => f.Random.Bool(0.3f) ? f.Address.SecondaryAddress() : null)
            .RuleFor(a => a.City, f => f.Address.City())
            .RuleFor(a => a.State, f => f.Address.StateAbbr())
            .RuleFor(a => a.PostalCode, f => f.Address.ZipCode())
            .RuleFor(a => a.Country, "USA")
            .RuleFor(a => a.PhoneNumber, f => f.Phone.PhoneNumber())
            .RuleFor(a => a.IsDefault, f => f.Random.Bool(0.5f))
            .RuleFor(a => a.AddressType, f => f.PickRandom("Shipping", "Billing", "Both"));

        addresses = addressFaker.Generate(200);
        context.Addresses.AddRange(addresses);

        await context.SaveChangesAsync();
    }
}

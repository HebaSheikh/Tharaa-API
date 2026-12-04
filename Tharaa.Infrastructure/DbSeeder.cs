using Tharaa.Domain.Entities;

/// <summary>Demo data so a fresh clone shows something. Runs only when Seed:Enabled is true.</summary>
public static class DbSeeder
{
    public static async Task SeedAsync(TharaaDbContext db)
    {
        if (db.Categories.Any()) return;

        var electronics = new Category { Id = Guid.NewGuid(), Name = "Electronics", Description = "Devices and accessories" };
        var books = new Category { Id = Guid.NewGuid(), Name = "Books", Description = "Printed and digital books" };
        db.Categories.AddRange(electronics, books);
        db.Products.AddRange(
            new Product { Id = Guid.NewGuid(), Name = "Wireless Mouse", Description = "2.4 GHz optical mouse", Price = 19.99m, Stock = 50, CategoryId = electronics.Id },
            new Product { Id = Guid.NewGuid(), Name = "Mechanical Keyboard", Description = "Tenkeyless, brown switches", Price = 79.90m, Stock = 25, CategoryId = electronics.Id },
            new Product { Id = Guid.NewGuid(), Name = "Clean Code", Description = "A handbook of agile software craftsmanship", Price = 34.50m, Stock = 12, CategoryId = books.Id });
        await db.SaveChangesAsync();
    }
}

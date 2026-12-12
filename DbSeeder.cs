using ProductCatalog.Api.Models;

namespace ProductCatalog.Api.Data;

/// <summary>Наполняет БД тестовыми данными, если она пуста.</summary>
public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Categories.Any())
            return;

        var electronics = new ProductCategory { Name = "Электроника", Description = "Гаджеты и техника" };
        var books = new ProductCategory { Name = "Книги", Description = "Печатные издания" };

        db.Categories.AddRange(electronics, books);
        db.Products.AddRange(
            new Product { Name = "Смартфон X", Description = "Смартфон с экраном 6.5 дюйма", Price = 29990m, Category = electronics },
            new Product { Name = "Наушники Y", Description = "Беспроводные наушники", Price = 4990m, Category = electronics },
            new Product { Name = "Преступление и наказание", Description = "Роман Ф. М. Достоевского", Price = 650m, Category = books });

        db.SaveChanges();
    }
}

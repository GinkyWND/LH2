namespace ProductCatalog.Api.Models;

/// <summary>Категория товара.</summary>
public class ProductCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    // Навигационное свойство: категория содержит товары
    public ICollection<Product> Products { get; set; } = new List<Product>();
}

/// <summary>Товар.</summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }

    public ProductCategory? Category { get; set; }
}

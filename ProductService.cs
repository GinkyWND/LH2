using Microsoft.EntityFrameworkCore;
using ProductCatalog.Api.DTOs;
using ProductCatalog.Api.Errors;
using ProductCatalog.Api.Models;
using ProductCatalog.Api.Repositories;

namespace ProductCatalog.Api.Services;

public interface IProductService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync(int? categoryId = null, CancellationToken ct = default);
    Task<ProductDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProductDto> CreateAsync(ProductRequest request, CancellationToken ct = default);
    Task<ProductDto> UpdateAsync(int id, ProductRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>Бизнес-логика работы с товарами.</summary>
public class ProductService(
    IRepository<Product> products,
    IRepository<ProductCategory> categories) : IProductService
{
    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(int? categoryId = null, CancellationToken ct = default)
    {
        var query = products.Query();

        // Необязательный фильтр по категории
        if (categoryId is not null)
            query = query.Where(p => p.CategoryId == categoryId);

        var items = await query.OrderBy(p => p.Name).ToListAsync(ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<ProductDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        ToDto(await GetEntityAsync(id, ct));

    public async Task<ProductDto> CreateAsync(ProductRequest request, CancellationToken ct = default)
    {
        await EnsureCategoryExistsAsync(request.CategoryId, ct);

        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            CategoryId = request.CategoryId
        };

        await products.AddAsync(product, ct);
        await products.SaveChangesAsync(ct);
        return ToDto(product);
    }

    public async Task<ProductDto> UpdateAsync(int id, ProductRequest request, CancellationToken ct = default)
    {
        var product = await GetEntityAsync(id, ct);
        await EnsureCategoryExistsAsync(request.CategoryId, ct);

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.CategoryId = request.CategoryId;

        await products.SaveChangesAsync(ct);
        return ToDto(product);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var product = await GetEntityAsync(id, ct);
        products.Remove(product);
        await products.SaveChangesAsync(ct);
    }

    private async Task<Product> GetEntityAsync(int id, CancellationToken ct) =>
        await products.FindAsync(id, ct)
        ?? throw new NotFoundException($"Товар с Id={id} не найден.");

    private async Task EnsureCategoryExistsAsync(int categoryId, CancellationToken ct)
    {
        if ((await categories.FindAsync(categoryId, ct)) is null)
            throw new BadRequestException($"Категория с Id={categoryId} не существует.");
    }

    private static ProductDto ToDto(Product p) =>
        new(p.Id, p.Name, p.Description, p.Price, p.CategoryId);
}

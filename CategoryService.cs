using Microsoft.EntityFrameworkCore;
using ProductCatalog.Api.DTOs;
using ProductCatalog.Api.Errors;
using ProductCatalog.Api.Models;
using ProductCatalog.Api.Repositories;

namespace ProductCatalog.Api.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct = default);
    Task<CategoryDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<CategoryDto> CreateAsync(CategoryRequest request, CancellationToken ct = default);
    Task<CategoryDto> UpdateAsync(int id, CategoryRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

/// <summary>Бизнес-логика работы с категориями.</summary>
public class CategoryService(
    IRepository<ProductCategory> categories,
    IRepository<Product> products) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await categories.Query().OrderBy(c => c.Name).ToListAsync(ct);
        return items.Select(ToDto).ToList();
    }

    public async Task<CategoryDto> GetByIdAsync(int id, CancellationToken ct = default) =>
        ToDto(await GetEntityAsync(id, ct));

    public async Task<CategoryDto> CreateAsync(CategoryRequest request, CancellationToken ct = default)
    {
        await EnsureNameIsFreeAsync(request.Name, excludeId: null, ct);

        var category = new ProductCategory
        {
            Name = request.Name,
            Description = request.Description
        };

        await categories.AddAsync(category, ct);
        await categories.SaveChangesAsync(ct);
        return ToDto(category);
    }

    public async Task<CategoryDto> UpdateAsync(int id, CategoryRequest request, CancellationToken ct = default)
    {
        var category = await GetEntityAsync(id, ct);
        await EnsureNameIsFreeAsync(request.Name, excludeId: id, ct);

        category.Name = request.Name;
        category.Description = request.Description;

        await categories.SaveChangesAsync(ct);
        return ToDto(category);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var category = await GetEntityAsync(id, ct);

        bool hasProducts = await products.Query().AnyAsync(p => p.CategoryId == id, ct);
        if (hasProducts)
            throw new ConflictException("Нельзя удалить категорию, в которой есть товары.");

        categories.Remove(category);
        await categories.SaveChangesAsync(ct);
    }

    private async Task<ProductCategory> GetEntityAsync(int id, CancellationToken ct) =>
        await categories.FindAsync(id, ct)
        ?? throw new NotFoundException($"Категория с Id={id} не найдена.");

    private async Task EnsureNameIsFreeAsync(string name, int? excludeId, CancellationToken ct)
    {
        bool taken = await categories.Query()
            .AnyAsync(c => c.Name == name && (excludeId == null || c.Id != excludeId), ct);

        if (taken)
            throw new ConflictException($"Категория с названием '{name}' уже существует.");
    }

    private static CategoryDto ToDto(ProductCategory c) => new(c.Id, c.Name, c.Description);
}

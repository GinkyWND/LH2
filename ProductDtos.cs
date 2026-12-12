using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Api.DTOs;

/// <summary>Ответ API с данными товара.</summary>
public record ProductDto(int Id, string Name, string Description, decimal Price, int CategoryId);

/// <summary>Запрос на создание или обновление товара (с валидацией).</summary>
public record ProductRequest(
    [Required(ErrorMessage = "Название товара обязательно.")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 200 символов.")]
    string Name,

    [Required(ErrorMessage = "Описание товара обязательно.")]
    [StringLength(2000, MinimumLength = 1, ErrorMessage = "Описание не длиннее 2000 символов.")]
    string Description,

    [Range(typeof(decimal), "0.01", "1000000000", ErrorMessage = "Цена должна быть больше 0.")]
    decimal Price,

    [Range(1, int.MaxValue, ErrorMessage = "Укажите корректный CategoryId.")]
    int CategoryId);

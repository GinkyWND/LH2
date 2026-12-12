using System.ComponentModel.DataAnnotations;

namespace ProductCatalog.Api.DTOs;

/// <summary>Ответ API с данными категории.</summary>
public record CategoryDto(int Id, string Name, string? Description);

/// <summary>Запрос на создание или обновление категории (с валидацией).</summary>
public record CategoryRequest(
    [Required(ErrorMessage = "Название категории обязательно.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Название должно быть от 2 до 100 символов.")]
    string Name,

    [StringLength(500, ErrorMessage = "Описание не длиннее 500 символов.")]
    string? Description);

namespace ProductCatalog.Api.Errors;

/// <summary>Ресурс не найден (HTTP 404).</summary>
public class NotFoundException(string message) : Exception(message) { }

/// <summary>Конфликт с текущим состоянием данных (HTTP 409).</summary>
public class ConflictException(string message) : Exception(message) { }

/// <summary>Некорректные данные, нарушающие бизнес-правила (HTTP 400).</summary>
public class BadRequestException(string message) : Exception(message) { }

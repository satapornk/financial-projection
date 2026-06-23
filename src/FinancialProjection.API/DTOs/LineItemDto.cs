namespace FinancialProjection.API.DTOs;

public record LineItemDto(
    int Id,
    string Tab,
    string? SubCategory,
    int? SubCategoryId,
    string? SubCategoryName,
    int? TemplateItemId,
    string Name,
    int SortOrder,
    bool IsDefault
);

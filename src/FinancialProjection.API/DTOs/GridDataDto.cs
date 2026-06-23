namespace FinancialProjection.API.DTOs;

public record MonthAmountDto(byte Month, decimal Amount, string? Note);

public record GridDataDto(
    int LineItemId,
    string Name,
    string? SubCategory,
    int? SubCategoryId,
    string? SubCategoryName,
    int? TemplateItemId,
    bool IsDefault,
    List<MonthAmountDto> Entries
);

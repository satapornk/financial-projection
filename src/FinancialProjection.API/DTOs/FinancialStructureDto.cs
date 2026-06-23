using FluentValidation;

namespace FinancialProjection.API.DTOs;

public record FinancialCategoryDto(
    int Id,
    string Code,
    string Name,
    int SortOrder,
    bool IsSystem
);

public record FinancialSubCategoryDto(
    int Id,
    int CategoryId,
    string CategoryCode,
    string Code,
    string Name,
    int SortOrder,
    bool IsSystem
);

public record LineItemTemplateDto(
    int Id,
    int CategoryId,
    string CategoryCode,
    int? SubCategoryId,
    string? SubCategoryName,
    string Name,
    int SortOrder,
    bool IsSystem,
    bool IsEnabled
);

public record CreateFinancialSubCategoryRequest(string CategoryCode, string Name, int Year);

public record UpdateFinancialSubCategoryRequest(string Name, int Year);

public record CreateLineItemTemplateRequest(
    string CategoryCode,
    int? SubCategoryId,
    string Name,
    int Year
);

public record UpdateLineItemTemplateRequest(
    string Name,
    int? SubCategoryId,
    int Year
);

public record ToggleLineItemTemplateRequest(bool Enabled, int Year);

public class CreateFinancialSubCategoryRequestValidator : AbstractValidator<CreateFinancialSubCategoryRequest>
{
    public CreateFinancialSubCategoryRequestValidator()
    {
        RuleFor(x => x.CategoryCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Year).InclusiveBetween(1900, 2100);
    }
}

public class UpdateFinancialSubCategoryRequestValidator : AbstractValidator<UpdateFinancialSubCategoryRequest>
{
    public UpdateFinancialSubCategoryRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Year).InclusiveBetween(1900, 2100);
    }
}

public class CreateLineItemTemplateRequestValidator : AbstractValidator<CreateLineItemTemplateRequest>
{
    public CreateLineItemTemplateRequestValidator()
    {
        RuleFor(x => x.CategoryCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Year).InclusiveBetween(1900, 2100);
    }
}

public class UpdateLineItemTemplateRequestValidator : AbstractValidator<UpdateLineItemTemplateRequest>
{
    public UpdateLineItemTemplateRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Year).InclusiveBetween(1900, 2100);
    }
}

public class ToggleLineItemTemplateRequestValidator : AbstractValidator<ToggleLineItemTemplateRequest>
{
    public ToggleLineItemTemplateRequestValidator()
    {
        RuleFor(x => x.Year).InclusiveBetween(1900, 2100);
    }
}

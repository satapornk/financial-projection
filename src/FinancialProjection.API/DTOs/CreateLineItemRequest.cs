using FluentValidation;

namespace FinancialProjection.API.DTOs;

public record CreateLineItemRequest(
    string Name,
    string Tab,
    string? SubCategory,
    int Year,
    int? SubCategoryId = null
);

public class CreateLineItemRequestValidator : AbstractValidator<CreateLineItemRequest>
{
    private static readonly string[] ValidTabs = ["Income", "Expenses", "Assets", "Debts"];
    private static readonly string[] ValidSubCategories = ["Fixed", "Variable", "Investment", "Saving"];

    public CreateLineItemRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Tab).NotEmpty().Must(t => ValidTabs.Contains(t))
            .WithMessage("Tab must be one of: Income, Expenses, Assets, Debts");
        RuleFor(x => x.SubCategory)
            .Must(sc => sc == null || ValidSubCategories.Contains(sc))
            .WithMessage("SubCategory must be one of: Fixed, Variable, Investment, Saving");
        RuleFor(x => x.Year).InclusiveBetween(1900, 2100);
    }
}

public record RenameLineItemRequest(string Name, string? SubCategory, int? SubCategoryId = null);

public class RenameLineItemRequestValidator : AbstractValidator<RenameLineItemRequest>
{
    private static readonly string[] ValidSubCategories = ["Fixed", "Variable", "Investment", "Saving"];

    public RenameLineItemRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.SubCategory)
            .Must(sc => sc == null || ValidSubCategories.Contains(sc))
            .WithMessage("SubCategory must be one of: Fixed, Variable, Investment, Saving");
    }
}

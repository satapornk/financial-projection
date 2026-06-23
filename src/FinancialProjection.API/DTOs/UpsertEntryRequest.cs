using FluentValidation;

namespace FinancialProjection.API.DTOs;

public record UpsertEntryRequest(decimal Amount, string? Note);

public class UpsertEntryRequestValidator : AbstractValidator<UpsertEntryRequest>
{
    public UpsertEntryRequestValidator()
    {
        RuleFor(x => x.Amount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Note).MaximumLength(500).When(x => x.Note is not null);
    }
}

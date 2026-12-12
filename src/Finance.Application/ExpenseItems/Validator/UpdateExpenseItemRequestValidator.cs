using Finance.Application.ExpenseItems.DTO;
using Finance.Domain.Constants;
using FluentValidation;

namespace Finance.Application.ExpenseItems.Validator;

/// <summary>
/// Валидатор запроса на изменение статьи расходов. Проверяет формат полей;
/// существование категории и уникальность названия внутри категории проверяются в сервисе.
/// </summary>
public sealed class UpdateExpenseItemRequestValidator: AbstractValidator<UpdateExpenseItemRequest>
{
    /// <summary>
    /// Настраивает правила проверки запроса на изменение статьи расходов.
    /// </summary>
    public UpdateExpenseItemRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .WithMessage("Название статьи расхода обязательно для заполнения.")
            .MaximumLength(FinanceLimits.MaxNameLength)
            .WithMessage($"Название статьи расхода не должно превышать {FinanceLimits.MaxNameLength} символов.");

        RuleFor(request => request.CategoryId)
            .NotEmpty()
            .WithMessage("Необходимо указать категорию статьи расхода.");
    }
}

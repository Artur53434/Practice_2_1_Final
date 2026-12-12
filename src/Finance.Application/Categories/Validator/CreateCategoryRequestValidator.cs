using Finance.Application.Categories.DTO;
using Finance.Domain.Constants;
using Finance.Domain.Rules;
using FluentValidation;

namespace Finance.Application.Categories.Validator;

/// <summary>
/// Валидатор запроса на создание категории расходов. Проверяет формат полей;
/// проверка уникальности названия выполняется в сервисе, так как требует доступа к данным.
/// </summary>
public sealed class CreateCategoryRequestValidator: AbstractValidator<CreateCategoryRequest>
{
    /// <summary>
    /// Настраивает правила проверки запроса на создание категории.
    /// </summary>
    public CreateCategoryRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .WithMessage("Название категории обязательно для заполнения.")
            .MaximumLength(FinanceLimits.MaxNameLength)
            .WithMessage($"Название категории не должно превышать {FinanceLimits.MaxNameLength} символов.");

        RuleFor(request => request.MonthlyBudget)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("Месячный бюджет категории не может быть отрицательным.")
            .Must(MoneyRules.HasMoneyScale)
            .WithMessage($"Месячный бюджет допускает не более {FinanceLimits.MoneyScale} знаков после запятой.");
    }
}

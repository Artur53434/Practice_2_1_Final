using Finance.Application.Transactions.DTO;
using Finance.Domain.Constants;
using Finance.Domain.Rules;
using FluentValidation;

namespace Finance.Application.Transactions.Validator;

/// <summary>
/// Валидатор запроса на изменение транзакции. Проверяет формат полей;
/// правило «замороженной» статьи и дневной лимит проверяются в доменном сервисе.
/// </summary>
public sealed class UpdateTransactionRequestValidator: AbstractValidator<UpdateTransactionRequest>
{
    /// <summary>
    /// Настраивает правила проверки запроса на изменение транзакции.
    /// </summary>
    public UpdateTransactionRequestValidator()
    {
        RuleFor(request => request.Date)
            .Must(date => date != default)
            .WithMessage("Дата транзакции обязательна для заполнения.");

        RuleFor(request => request.Amount)
            .GreaterThan(0m)
            .WithMessage("Сумма транзакции должна быть положительной.")
            .Must(MoneyRules.HasMoneyScale)
            .WithMessage($"Сумма транзакции допускает не более {FinanceLimits.MoneyScale} знаков после запятой.");

        RuleFor(request => request.Comment)
            .MaximumLength(FinanceLimits.MaxCommentLength)
            .WithMessage($"Комментарий не должен превышать {FinanceLimits.MaxCommentLength} символов.");

        RuleFor(request => request.ExpenseItemId)
            .NotEmpty()
            .WithMessage("Необходимо указать статью расхода.");
    }
}

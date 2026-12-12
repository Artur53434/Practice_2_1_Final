using Finance.Application.Transactions.DTO;
using Finance.Domain.Constants;
using Finance.Domain.Rules;
using FluentValidation;

namespace Finance.Application.Transactions.Validator;

/// <summary>
/// Валидатор запроса на создание транзакции. Проверяет формат полей;
/// активность статьи и дневной лимит проверяются в сервисах, так как требуют доступа к данным.
/// </summary>
public sealed class CreateTransactionRequestValidator: AbstractValidator<CreateTransactionRequest>
{
    /// <summary>
    /// Настраивает правила проверки запроса на создание транзакции.
    /// </summary>
    public CreateTransactionRequestValidator()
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

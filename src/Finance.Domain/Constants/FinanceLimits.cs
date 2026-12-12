namespace Finance.Domain.Constants;

/// <summary>
/// Числовые ограничения и пороги бизнес-правил предметной области.
/// Все пороги собраны в одном месте, чтобы исключить «магические числа» в коде
/// (требование раздела 6 ТЗ).
/// </summary>
public static class FinanceLimits
{
    /// <summary>
    /// Максимальная суммарная сумма всех транзакций за один календарный день, ₽
    /// (техническое ограничение; ровно <c>1 000 000</c> допустимо).
    /// </summary>
    public const decimal DailyLimit = 1_000_000m;

    /// <summary>
    /// Верхняя граница «экономного» дня, ₽ (не включается): сумма меньше этого значения
    /// даёт зелёный стикер.
    /// </summary>
    public const decimal EconomicalDayThreshold = 500m;

    /// <summary>
    /// Верхняя граница «обычного» дня, ₽ (включается): сумма от
    /// <see cref="EconomicalDayThreshold"/> до этого значения включительно даёт жёлтый стикер.
    /// </summary>
    public const decimal NormalDayThreshold = 2_000m;

    /// <summary>
    /// Минимально допустимая длина названия категории или статьи расхода.
    /// </summary>
    public const int MinNameLength = 1;

    /// <summary>
    /// Максимально допустимая длина названия категории или статьи расхода.
    /// </summary>
    public const int MaxNameLength = 100;

    /// <summary>
    /// Максимально допустимая длина комментария транзакции.
    /// </summary>
    public const int MaxCommentLength = 200;

    /// <summary>
    /// Количество знаков после запятой для денежных сумм (точность <c>decimal(18,2)</c>).
    /// </summary>
    public const int MoneyScale = 2;
}

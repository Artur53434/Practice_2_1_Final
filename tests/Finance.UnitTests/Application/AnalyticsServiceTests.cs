using Finance.Application.Analytics;
using Finance.Application.Analytics.DTO;
using Finance.Domain.Enums;
using Finance.Domain.Exceptions;
using Finance.UnitTests.Fakes;

namespace Finance.UnitTests.Application;

/// <summary>
/// Тесты сервиса аналитики: разбивка дня по категориям и ряд трат по дням месяца.
/// </summary>
public sealed class AnalyticsServiceTests
{
    private static readonly DateOnly TestDate = new(2026, 12, 7);

    [Fact]
    public async Task GetCategoryBreakdownAsync_MultipleCategories_ReturnsCategoriesSortedByAmountDescending()
    {
        var repository = new FakeAnalyticsRepository();
        repository.CategoryTotals.Add(new CategoryPeriodTotal(Guid.NewGuid(), "Продукты", 0m, true, 300m));
        repository.CategoryTotals.Add(new CategoryPeriodTotal(Guid.NewGuid(), "Такси", 0m, true, 700m));
        AnalyticsService service = CreateService(repository);

        CategoryBreakdownResponse response = await service.GetCategoryBreakdownAsync(TestDate, CancellationToken.None);

        Assert.Equal(TestDate, response.Date);
        Assert.Equal(1_000m, response.TotalAmount);
        Assert.Collection(
            response.Categories,
            first => Assert.Equal("Такси", first.CategoryName),
            second => Assert.Equal("Продукты", second.CategoryName));
    }

    [Fact]
    public async Task GetCategoryBreakdownAsync_CategoriesWithoutExpenses_AreExcluded()
    {
        var repository = new FakeAnalyticsRepository();
        repository.CategoryTotals.Add(new CategoryPeriodTotal(Guid.NewGuid(), "Продукты", 10_000m, true, 300m));
        repository.CategoryTotals.Add(new CategoryPeriodTotal(Guid.NewGuid(), "Пустая", 5_000m, true, 0m));
        AnalyticsService service = CreateService(repository);

        CategoryBreakdownResponse response = await service.GetCategoryBreakdownAsync(TestDate, CancellationToken.None);

        CategoryAmountResponse category = Assert.Single(response.Categories);
        Assert.Equal("Продукты", category.CategoryName);
    }

    [Fact]
    public async Task GetCategoryBreakdownAsync_EmptyDay_ReturnsZeroTotalAndEmptyCategories()
    {
        var repository = new FakeAnalyticsRepository();
        AnalyticsService service = CreateService(repository);

        CategoryBreakdownResponse response = await service.GetCategoryBreakdownAsync(TestDate, CancellationToken.None);

        Assert.Equal(0m, response.TotalAmount);
        Assert.Empty(response.Categories);
    }

    [Fact]
    public async Task GetCategoryBreakdownAsync_NullDate_UsesToday()
    {
        var repository = new FakeAnalyticsRepository();
        AnalyticsService service = CreateService(repository);

        CategoryBreakdownResponse response = await service.GetCategoryBreakdownAsync(null, CancellationToken.None);

        Assert.Equal(DateOnly.FromDateTime(DateTime.Now), response.Date);
        Assert.Equal(response.Date, repository.LastCategoryFrom);
        Assert.Equal(response.Date, repository.LastCategoryTo);
    }

    [Fact]
    public async Task GetDailySeriesAsync_MonthWithGaps_ReturnsEveryDayWithZeroAmount()
    {
        var repository = new FakeAnalyticsRepository();
        repository.DailyTotals.Add(new DayAmountTotal(new DateOnly(2026, 12, 1), 400m));
        repository.DailyTotals.Add(new DayAmountTotal(new DateOnly(2026, 12, 15), 2_500m));
        AnalyticsService service = CreateService(repository);

        DailySeriesResponse response = await service.GetDailySeriesAsync("2026-12", CancellationToken.None);

        Assert.Equal("2026-12", response.Month);
        Assert.Equal(31, response.Days.Count);
        Assert.Equal(400m, response.Days[0].Amount);
        Assert.Equal(0m, response.Days[1].Amount);
        Assert.Equal(2_500m, response.Days[14].Amount);
        Assert.Equal(2_900m, response.TotalAmount);
    }

    [Fact]
    public async Task GetDailySeriesAsync_EmptyMonth_ReturnsAllDaysWithGreenSticker()
    {
        var repository = new FakeAnalyticsRepository();
        AnalyticsService service = CreateService(repository);

        DailySeriesResponse response = await service.GetDailySeriesAsync("2026-02", CancellationToken.None);

        Assert.Equal(28, response.Days.Count);
        Assert.Equal(0m, response.TotalAmount);
        Assert.All(response.Days, day => Assert.Equal(DaySticker.Green, day.Sticker));
    }

    [Theory]
    [InlineData("300", DaySticker.Green)]
    [InlineData("500", DaySticker.Yellow)]
    [InlineData("2000", DaySticker.Yellow)]
    [InlineData("2000.01", DaySticker.Red)]
    public async Task GetDailySeriesAsync_StickerBoundaries_AreAppliedPerDay(string amountText, DaySticker expectedSticker)
    {
        decimal amount = decimal.Parse(amountText, System.Globalization.CultureInfo.InvariantCulture);
        var repository = new FakeAnalyticsRepository();
        repository.DailyTotals.Add(new DayAmountTotal(new DateOnly(2026, 12, 7), amount));
        AnalyticsService service = CreateService(repository);

        DailySeriesResponse response = await service.GetDailySeriesAsync("2026-12", CancellationToken.None);

        Assert.Equal(expectedSticker, response.Days[6].Sticker);
    }

    [Fact]
    public async Task GetDailySeriesAsync_MalformedMonth_ThrowsValidationException()
    {
        var repository = new FakeAnalyticsRepository();
        AnalyticsService service = CreateService(repository);

        await Assert.ThrowsAsync<ValidationException>(
            () => service.GetDailySeriesAsync("2026-13", CancellationToken.None));
    }

    [Fact]
    public async Task GetDailySeriesAsync_NullMonth_UsesCurrentMonth()
    {
        var repository = new FakeAnalyticsRepository();
        AnalyticsService service = CreateService(repository);
        var today = DateOnly.FromDateTime(DateTime.Now);

        DailySeriesResponse response = await service.GetDailySeriesAsync(null, CancellationToken.None);

        Assert.Equal(today.ToString("yyyy-MM", System.Globalization.CultureInfo.InvariantCulture), response.Month);
        Assert.Equal(new DateOnly(today.Year, today.Month, 1), repository.LastDailyFrom);
        Assert.Equal(DateTime.DaysInMonth(today.Year, today.Month), response.Days.Count);
    }

    private static AnalyticsService CreateService(FakeAnalyticsRepository repository)
    {
        return new AnalyticsService(new FakeTransactionRepository(), repository);
    }
}

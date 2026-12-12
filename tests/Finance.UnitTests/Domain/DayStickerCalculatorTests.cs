using System.Globalization;
using Finance.Domain.Enums;
using Finance.Domain.Services;

namespace Finance.UnitTests.Domain;

/// <summary>
/// Тесты границ «стикера» дня: 500 ₽ и 2000 ₽ относятся к жёлтой зоне включительно.
/// </summary>
public sealed class DayStickerCalculatorTests
{
    [Theory]
    [InlineData("0")]
    [InlineData("499.99")]
    [InlineData("100")]
    public void Calculate_AmountBelowEconomicalThreshold_ReturnsGreen(string amountText)
    {
        decimal amount = ParseAmount(amountText);

        DaySticker sticker = DayStickerCalculator.Calculate(amount);

        Assert.Equal(DaySticker.Green, sticker);
    }

    [Theory]
    [InlineData("500")]
    [InlineData("1200.50")]
    [InlineData("2000")]
    public void Calculate_AmountWithinNormalRange_ReturnsYellow(string amountText)
    {
        decimal amount = ParseAmount(amountText);

        DaySticker sticker = DayStickerCalculator.Calculate(amount);

        Assert.Equal(DaySticker.Yellow, sticker);
    }

    [Theory]
    [InlineData("2000.01")]
    [InlineData("3500")]
    public void Calculate_AmountAboveNormalThreshold_ReturnsRed(string amountText)
    {
        decimal amount = ParseAmount(amountText);

        DaySticker sticker = DayStickerCalculator.Calculate(amount);

        Assert.Equal(DaySticker.Red, sticker);
    }

    [Fact]
    public void Calculate_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DayStickerCalculator.Calculate(-1m));
    }

    private static decimal ParseAmount(string amountText)
    {
        return decimal.Parse(amountText, CultureInfo.InvariantCulture);
    }
}

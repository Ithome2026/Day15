using src;

namespace test;

public class ConcertTicketPriceCalculatorTests
{
    [Theory]
    [InlineData(29, 1000)]
    [InlineData(45, 800)]
    public void Calculate_開賣且尚有庫存_依購票時間回傳票價(
        int daysBeforeEvent,
        decimal expectedPrice)
    {
        var calculator = new ConcertTicketPriceCalculator(ticketInventory: 10);
        calculator.OpenSales();

        var result = calculator.Calculate(
            originalPrice: 1000m,
            daysBeforeEvent: daysBeforeEvent);

        Assert.Equal(expectedPrice, result);
    }
}
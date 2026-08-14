using src;

namespace test;

public class ConcertTicketPriceCalculatorTests
{
    [Theory]
    [InlineData(29, 1000)]
    [InlineData(30, 800)]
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
    
    [Fact]
    public void Calculate_尚未開賣_應拒絕計價()
    {
        var calculator = new ConcertTicketPriceCalculator(ticketInventory: 10);

        Assert.Throws<SoldOutException>(() => calculator.Calculate(
            originalPrice: 1000m,
            daysBeforeEvent: 45));
    }
    

    [Fact]
    public void Calculate_已售罄_應拒絕計價()
    {
        var calculator = new ConcertTicketPriceCalculator(ticketInventory: 0);
        calculator.OpenSales();

        Assert.Throws<SoldOutException>(() => calculator.Calculate(
            originalPrice: 1000m,
            daysBeforeEvent: 45));
    }

}
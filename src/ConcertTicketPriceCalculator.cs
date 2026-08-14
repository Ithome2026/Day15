namespace src;

public class ConcertTicketPriceCalculator
{
    private bool _salesOpen;
    private int _remainingTickets;
    
    public ConcertTicketPriceCalculator(int ticketInventory)
    {
        _salesOpen = false;
        _remainingTickets = ticketInventory;
    }

    public void OpenSales() => _salesOpen = true;
    
    public decimal Calculate(
        decimal originalPrice,
        int daysBeforeEvent)
    {
        if (!_salesOpen || _remainingTickets <= 0)
            throw new SoldOutException();

        var discountRate = daysBeforeEvent >= 30 ? 0.8m : 1m;
        return originalPrice * discountRate;
    }
}

public class SoldOutException : Exception;
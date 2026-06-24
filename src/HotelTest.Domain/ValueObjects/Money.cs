using HotelTest.Domain.Enums;

namespace HotelTest.Domain.ValueObjects;

public sealed class Money
{
    public Money()
    {
    }

    public Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public decimal Amount { get; set; }

    public Currency Currency { get; set; }
}
namespace ExpenseTrackingSystemApiNet.Domain.ValueObjects;

public record Money(decimal Amount, string Currency = "MXN")
{
    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new InvalidOperationException("Cannot add amounts with different currencies");
        return new Money(a.Amount + b.Amount, a.Currency);
    }

    public static Money Zero(string currency = "MXN") => new(0, currency);

    public override string ToString() => $"{Amount:F2} {Currency}";
}

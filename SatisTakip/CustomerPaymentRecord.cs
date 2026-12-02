namespace SatisTakip;

public sealed class CustomerPaymentRecord
{
    public DateTime Date { get; init; }
    public decimal Amount { get; init; }
    public decimal CashAmount { get; init; }
    public decimal CardAmount { get; init; }
}

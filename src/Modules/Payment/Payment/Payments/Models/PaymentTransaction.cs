namespace Payment.Payments.Models;

public class PaymentTransaction : Aggregate<Guid>
{
    public Guid CustomerId { get; private set; }
    public Guid? OrderId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = default!;
    public string Provider { get; private set; } = default!;
    public PaymentStatus Status { get; private set; }
    public string TransactionCode { get; private set; } = default!;
    public string? Description { get; private set; }

    public static PaymentTransaction Create(
        Guid id,
        Guid customerId,
        Guid? orderId,
        decimal amount,
        string currency,
        string provider,
        string? description)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        ArgumentException.ThrowIfNullOrWhiteSpace(provider);

        return new PaymentTransaction
        {
            Id = id,
            CustomerId = customerId,
            OrderId = orderId,
            Amount = amount,
            Currency = currency.ToUpperInvariant(),
            Provider = provider,
            Status = PaymentStatus.Pending,
            TransactionCode = $"PAY-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..30],
            Description = description
        };
    }

    public void MarkCompleted()
    {
        Status = PaymentStatus.Completed;
    }

    public void MarkFailed()
    {
        Status = PaymentStatus.Failed;
    }
}

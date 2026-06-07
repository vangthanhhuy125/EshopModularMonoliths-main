namespace Payment.Payments.Dtos;

public record PaymentTransactionDto(
    Guid Id,
    Guid CustomerId,
    Guid? OrderId,
    decimal Amount,
    string Currency,
    string Provider,
    PaymentStatus Status,
    string TransactionCode,
    string? Description);

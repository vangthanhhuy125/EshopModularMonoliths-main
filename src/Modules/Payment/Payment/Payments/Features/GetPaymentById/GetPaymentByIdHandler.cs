namespace Payment.Payments.Features.GetPaymentById;

public record GetPaymentByIdQuery(Guid Id)
    : IQuery<GetPaymentByIdResult>;
public record GetPaymentByIdResult(PaymentTransactionDto Payment);

internal class GetPaymentByIdHandler(PaymentDbContext dbContext)
    : IQueryHandler<GetPaymentByIdQuery, GetPaymentByIdResult>
{
    public async Task<GetPaymentByIdResult> Handle(GetPaymentByIdQuery query, CancellationToken cancellationToken)
    {
        var payment = await dbContext.PaymentTransactions
            .AsNoTracking()
            .SingleOrDefaultAsync(p => p.Id == query.Id, cancellationToken);

        if (payment is null)
        {
            throw new KeyNotFoundException($"Payment transaction with id {query.Id} was not found.");
        }

        return new GetPaymentByIdResult(payment.Adapt<PaymentTransactionDto>());
    }
}

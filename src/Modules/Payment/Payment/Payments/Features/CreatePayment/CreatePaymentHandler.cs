namespace Payment.Payments.Features.CreatePayment;

public record CreatePaymentCommand(
    Guid CustomerId,
    Guid? OrderId,
    decimal Amount,
    string Currency,
    string Provider,
    string? Description)
    : ICommand<CreatePaymentResult>;
public record CreatePaymentResult(Guid Id, string TransactionCode);

public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty().WithMessage("CustomerId is required");
        RuleFor(x => x.Amount).GreaterThan(0).WithMessage("Amount must be greater than 0");
        RuleFor(x => x.Currency).NotEmpty().Length(3).WithMessage("Currency must be a 3-letter ISO code");
        RuleFor(x => x.Provider).NotEmpty().WithMessage("Provider is required");
    }
}

internal class CreatePaymentHandler(PaymentDbContext dbContext)
    : ICommandHandler<CreatePaymentCommand, CreatePaymentResult>
{
    public async Task<CreatePaymentResult> Handle(CreatePaymentCommand command, CancellationToken cancellationToken)
    {
        var payment = PaymentTransaction.Create(
            Guid.NewGuid(),
            command.CustomerId,
            command.OrderId,
            command.Amount,
            command.Currency,
            command.Provider,
            command.Description);

        dbContext.PaymentTransactions.Add(payment);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new CreatePaymentResult(payment.Id, payment.TransactionCode);
    }
}

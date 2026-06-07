namespace Payment.Data.Configurations;

public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
{
    public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.CustomerId)
            .IsRequired();

        builder.Property(p => p.OrderId);

        builder.Property(p => p.Amount)
            .IsRequired();

        builder.Property(p => p.Currency)
            .IsRequired()
            .HasMaxLength(3);

        builder.Property(p => p.Provider)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(p => p.TransactionCode)
            .IsRequired()
            .HasMaxLength(64);

        builder.Property(p => p.Description)
            .HasMaxLength(250);

        builder.HasIndex(p => p.TransactionCode)
            .IsUnique();

        builder.HasIndex(p => p.CustomerId);
    }
}

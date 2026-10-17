using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class RequestConfiguration : IEntityTypeConfiguration<Request>
{
    public void Configure(EntityTypeBuilder<Request> builder)
    {
        builder.ToTable("Requests", t =>
        {
            t.HasCheckConstraint("CK_Requests_DepositContentType",
                "[DepositContentType] IN ('image/jpeg', 'image/png')");

            t.HasCheckConstraint("CK_Requests_RemainingContentType",
                "[RemainingContentType] IS NULL OR [RemainingContentType] IN ('image/jpeg', 'image/png')");

            t.HasCheckConstraint("CK_Requests_RemainingReceipt",
                "([RemainingReceipt] IS NULL AND [RemainingContentType] IS NULL) " +
                "OR ([RemainingReceipt] IS NOT NULL AND [RemainingContentType] IS NOT NULL)");
        });

        builder.HasKey(r => r.Id).HasName("PK_Requests");

        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd();

        // Computed + persisted: EF never inserts or updates it
        builder.Property(r => r.OrderCode)
            .HasMaxLength(20)
            .IsUnicode(false)
            .HasComputedColumnSql(
                "CAST('ORD-' + RIGHT(REPLICATE('0', 6) + CAST([Id] AS VARCHAR(20)), 6) AS VARCHAR(20))",
                stored: true);

        builder.Property(r => r.CustomerId)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(r => r.IsRead)
            .HasDefaultValue(false);

        builder.Property(r => r.DepositReceipt)
            .IsRequired()
            .HasColumnType("varbinary(max)");

        builder.Property(r => r.DepositContentType)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(r => r.RemainingReceipt)
            .HasColumnType("varbinary(max)");

        builder.Property(r => r.RemainingContentType)
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(r => r.CreatedAt)
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(r => r.UpdatedAt)
            .HasColumnType("datetime2(3)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.HasIndex(r => r.OrderCode)
            .IsUnique()
            .HasDatabaseName("UQ_Requests_OrderCode");

        builder.HasIndex(r => r.CustomerId)
            .HasDatabaseName("IX_Requests_CustomerId");

        builder.HasIndex(r => r.ServiceId)
            .HasDatabaseName("IX_Requests_ServiceId");

        // Admin list: unread first, newest first
        builder.HasIndex(r => new { r.IsRead, r.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("IX_Requests_IsRead_CreatedAt");

        builder.HasOne(r => r.Customer)
            .WithMany(c => c.Requests)
            .HasForeignKey(r => r.CustomerId)
            .HasConstraintName("FK_Requests_Customers_CustomerId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Service)
            .WithMany(s => s.Requests)
            .HasForeignKey(r => r.ServiceId)
            .HasConstraintName("FK_Requests_Services_ServiceId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
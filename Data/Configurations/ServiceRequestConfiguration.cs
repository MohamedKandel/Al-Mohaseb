using Al_Mohaseb_API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Al_Mohaseb_API.Data.Configurations;

public class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
{
    public void Configure(EntityTypeBuilder<ServiceRequest> builder)
    {
        builder.ToTable("ServiceRequests");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .ValueGeneratedOnAdd();

        builder.Property(r => r.OrderNumber)
            .IsRequired()
            .HasMaxLength(30)
            .IsUnicode(false);

        builder.Property(r => r.CustomerId)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(r => r.IsRead)
            .HasDefaultValue(false);

        builder.Property(r => r.DepositReceiptPath).HasMaxLength(500);
        builder.Property(r => r.RemainingReceiptPath).HasMaxLength(500);

        builder.Property(r => r.CreatedAt)
            .HasColumnType("datetime2(7)")
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(r => r.UpdatedAt)
            .HasColumnType("datetime2(7)");

        builder.HasIndex(r => r.OrderNumber)
            .IsUnique()
            .HasDatabaseName("UQ_ServiceRequests_OrderNumber");

        // Customer's "my orders" list (newest first)
        builder.HasIndex(r => new { r.CustomerId, r.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("IX_ServiceRequests_Customer");

        // Admin inbox: unread first, newest first
        builder.HasIndex(r => new { r.IsRead, r.CreatedAt })
            .IsDescending(false, true)
            .HasDatabaseName("IX_ServiceRequests_Inbox");

        builder.HasIndex(r => r.ServiceId)
            .HasDatabaseName("IX_ServiceRequests_Service");

        builder.HasOne(r => r.Customer)
            .WithMany(c => c.ServiceRequests)
            .HasForeignKey(r => r.CustomerId)
            .HasConstraintName("FK_ServiceRequests_Customer")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.Service)
            .WithMany(n => n.ServiceRequests)
            .HasForeignKey(r => r.ServiceId)
            .HasConstraintName("FK_ServiceRequests_Service")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
